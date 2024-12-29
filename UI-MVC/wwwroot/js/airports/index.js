const tablebody = document.getElementById('flightTableBody');
const airportId = document.getElementById('airportId');
const addBtn = document.getElementById('addFlight');
window.addEventListener('DOMContentLoaded', (event) => {
    init();
});

addBtn.addEventListener('click', addFlightToAirport);

document.getElementById('flightForm').addEventListener('submit', addFlightToAirport);

function init() {
    getFlights();
    loadAvailableFlights();
}

async function getFlights() {
    const response = await fetch(`/api/airports/${airportId.value}/flights`);
    if (response.status === 200) {
        tablebody.innerHTML = ''

        const flights = await response.json();
        for (const flight of flights) {
            const formattedDateTime = new Date(flight.departureDateTime).toLocaleString();
            tablebody.innerHTML += `
                <tr>
                    <td>${flight.type}</td>
                    <td>${formattedDateTime}</td>
                    <td>${flight.duration}</td>
                </tr>
                    `
        }
    }
}

async function addFlightToAirport() {
    const flightId = document.getElementById("flightSelect");
    const role = document.getElementById("airportRole");
    
    const response = await fetch(
        `/api/airports/${airportId.value}/add-flight`,
        {
            method: "POST",
            headers: {
                "Accept": "application/json",
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                airportId: airportId.value,
                FlightId: flightId.value,
                role: role.value,
            })
        }
    )
    if (response.status === 200) {
        getFlights();
        loadAvailableFlights();
    }
}


async function loadAvailableFlights() {
    const response = await fetch(`/api/airports/${airportId.value}/available-flights`);
    if (response.status === 200) {
        const flights = await response.json();
        const select = document.getElementById('flightSelect');
        select.innerHTML = '';
        for (const flight of flights) {
            const option = document.createElement('option');
            option.value = flight.id;
            option.text = `${flight.type} - ${new Date(flight.departureDateTime).toLocaleString()}`;
            select.appendChild(option);
        }
    }
}

    