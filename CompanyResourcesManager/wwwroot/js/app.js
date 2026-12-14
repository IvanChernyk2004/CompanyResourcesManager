
async function loadDevices(search = '') {
    try {
        const url = search
            ? `/api/Devices?search=${encodeURIComponent(search)}`
            : '/api/Devices';

        const response = await fetch(url);

        if (!response.ok) {
            throw new Error('Błąd podczas pobierania danych');
        }

        const devices = await response.json();
        const deviceList = document.getElementById('deviceList');

        deviceList.innerHTML = '';

        devices.forEach(device => {
            const row = document.createElement('tr');

            row.innerHTML = `
                <td>${device.id}</td>
                <td>${device.name}</td>
                <td>${device.category}</td>
                <td>${device.serialNumber}</td>
                <td>${device.status}</td>
                <td>
                    <button onclick="editDevice(${device.id})">Edytuj</button>
                    <button onclick="deleteDevice(${device.id})">Usuń</button>
                </td>
            `;

            deviceList.appendChild(row);
        });
    } catch (error) {
        alert('Nie udało się pobrać listy urządzeń.');
        console.error(error);
    }
}

function searchDevices() {
    const search = document.getElementById('searchInput').value;
    loadDevices(search);
}

async function editDevice(id) {
    try {
        const response = await fetch(`/api/Devices/${id}`);

        if (!response.ok) {
            throw new Error('Nie znaleziono urządzenia');
        }

        const device = await response.json();

        document.getElementById('deviceId').value = device.id;
        document.getElementById('name').value = device.name;
        document.getElementById('category').value = device.category;
        document.getElementById('description').value = device.description;
        document.getElementById('serialNumber').value = device.serialNumber;
        document.getElementById('status').value = device.status;

        document.getElementById('deviceForm').scrollIntoView({
            behavior: 'smooth'
        });
    } catch (error) {
        alert('Nie udało się pobrać danych urządzenia.');
        console.error(error);
    }
}

async function deleteDevice(id) {
    if (!confirm('Czy na pewno chcesz usunąć to urządzenie?')) {
        return;
    }

    try {
        const response = await fetch(`/api/Devices/${id}`, {
            method: 'DELETE'
        });

        if (!response.ok) {
            throw new Error('Błąd podczas usuwania urządzenia');
        }

        await loadDevices();
        alert('Urządzenie zostało usunięte.');
    } catch (error) {
        alert('Nie udało się usunąć urządzenia.');
        console.error(error);
    }
}

function resetForm() {
    document.getElementById('deviceForm').reset();
    document.getElementById('deviceId').value = '';
}

document.getElementById('deviceForm').addEventListener('submit', async function (event) {
    event.preventDefault();

    const id = document.getElementById('deviceId').value;

    const device = {
        id: id ? Number(id) : 0,
        name: document.getElementById('name').value,
        category: document.getElementById('category').value,
        description: document.getElementById('description').value,
        serialNumber: document.getElementById('serialNumber').value,
        status: document.getElementById('status').value
    };

    const url = id ? `/api/Devices/${id}` : '/api/Devices';
    const method = id ? 'PUT' : 'POST';

    try {
        const response = await fetch(url, {
            method: method,
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(device)
        });

        if (!response.ok) {
            throw new Error('Błąd podczas zapisywania urządzenia');
        }

        resetForm();
        await loadDevices();

        alert(id
            ? 'Urządzenie zostało zaktualizowane.'
            : 'Urządzenie zostało dodane.');
    } catch (error) {
        alert('Nie udało się zapisać urządzenia.');
        console.error(error);
    }
});

const connection = new signalR.HubConnectionBuilder()
    .withUrl("/deviceSyncHub")
    .withAutomaticReconnect()
    .build();

connection.on("ReceiveDeviceUpdate", async (message) => {
    console.log("Synchronization message received:", message);

    const search = document.getElementById('searchInput').value;
    await loadDevices(search);
});

document.addEventListener('DOMContentLoaded', async () => {
    await loadDevices();

    try {
        await connection.start();
        console.log("SignalR connected.");
    } catch (error) {
        console.error("SignalR connection error:", error);
    }
});
