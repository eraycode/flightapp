document.getElementById('updateDuration').addEventListener('click', async () => {
    const flightId = document.getElementById('flightId').value;
    const durationField = document.getElementById('durationField').value;
    const newDuration = parseFloat(durationField);
    console.log("flight id: " + flightId);
    const response = await fetch('/api/flights/' + flightId + '/update-duration/' + newDuration, {
        method: 'PUT',
        headers: {
            'Content-Type': 'application/json'
        }
    });

    if (response.ok) {
        alert('Flight duration updated successfully');
    } else {
        alert('Failed to update flight duration');
    }
});