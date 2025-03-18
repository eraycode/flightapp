const tablebody = document.getElementById('pilotTableBody');
const refreshButton = document.getElementById('refreshButton');

refreshButton.addEventListener('click', getPilots);

async function getPilots() {
    const response = await fetch('/api/pilots');
    if (response.status === 200) {
        tablebody.innerHTML = ''

        const pilots = await response.json();
        console.log(pilots);
        console.log(pilots[0]);
        for (const pilot of pilots) {
            tablebody.innerHTML += `
                <tr>
                    <td>${pilot.name}</td>
                    <td>${pilot.age}</td>
                    <td>${pilot.flightHours}</td>
                </tr>
                    `
        }
    }
}

getPilots();
    