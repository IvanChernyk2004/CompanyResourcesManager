
const API_BASE_URL = "https://localhost:7217";
const API_URL = `${API_BASE_URL}/api/Devices`;
const connection = new signalR.HubConnectionBuilder()
    .withUrl(`${API_BASE_URL}/deviceSyncHub`)
    .withAutomaticReconnect()
    .build();

connection.on("ReceiveDeviceUpdate", () => {
    loadDevices();
});

connection.start()
    .catch(error => console.error("SignalR connection error:", error));
const deviceList = document.getElementById("deviceList");
const deviceForm = document.getElementById("deviceForm");

async function loadDevices(search = "") {
    try {
        const url = search
            ? `${API_URL}?search=${encodeURIComponent(search)}`
            : API_URL;

        const response = await fetch(url);

        if (!response.ok) {
            throw new Error("Nie udało się pobrać urządzeń.");
        }

        const devices = await response.json();

        deviceList.innerHTML = "";

        devices.forEach(device => {
            const row = document.createElement("tr");

            const values = [
                device.id,
                device.name,
                device.category,
                device.serialNumber,
                device.status
            ];

            values.forEach(value => {
                const cell = document.createElement("td");
                cell.textContent = value ?? "";
                row.appendChild(cell);
            });

            const actionsCell = document.createElement("td");

            const editButton = document.createElement("button");
            editButton.textContent = "Edytuj";
            editButton.addEventListener("click", () => editDevice(device));

            const deleteButton = document.createElement("button");
            deleteButton.textContent = "Usuń";
            deleteButton.addEventListener("click", () => deleteDevice(device.id));

            actionsCell.append(editButton, deleteButton);
            row.appendChild(actionsCell);

            deviceList.appendChild(row);
        });
    } catch (error) {
        alert(error.message);
    }
}

function searchDevices() {
    const search = document.getElementById("searchInput").value.trim();
    loadDevices(search);
}

function editDevice(device) {
    document.getElementById("deviceId").value = device.id;
    document.getElementById("name").value = device.name;
    document.getElementById("category").value = device.category;
    document.getElementById("description").value = device.description;
    document.getElementById("serialNumber").value = device.serialNumber;
    document.getElementById("status").value = device.status;

    document.getElementById("name").focus();
}

async function deleteDevice(id) {
    if (!confirm("Czy na pewno chcesz usunąć to urządzenie?")) {
        return;
    }

    try {
        const response = await fetch(`${API_URL}/${id}`, {
            method: "DELETE"
        });

        if (!response.ok) {
            throw new Error("Nie udało się usunąć urządzenia.");
        }

        alert("Urządzenie zostało usunięte.");
        loadDevices();
    } catch (error) {
        alert(error.message);
    }
}

function resetForm() {
    deviceForm.reset();
    document.getElementById("deviceId").value = "";
}

deviceForm.addEventListener("submit", async event => {
    event.preventDefault();

    const id = document.getElementById("deviceId").value;

    const device = {
        id: id ? Number(id) : 0,
        name: document.getElementById("name").value,
        category: document.getElementById("category").value,
        description: document.getElementById("description").value,
        serialNumber: document.getElementById("serialNumber").value,
        status: document.getElementById("status").value
    };

    const url = id ? `${API_URL}/${id}` : API_URL;
    const method = id ? "PUT" : "POST";

    try {
        const response = await fetch(url, {
            method: method,
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(device)
        });

        if (!response.ok) {
            throw new Error("Nie udało się zapisać urządzenia.");
        }

        alert(id
            ? "Urządzenie zostało zaktualizowane."
            : "Urządzenie zostało dodane.");

        resetForm();
        loadDevices();
    } catch (error) {
        alert(error.message);
    }
});

loadDevices();
