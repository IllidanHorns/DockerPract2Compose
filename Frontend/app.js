document.addEventListener('DOMContentLoaded', function () {
    const appDiv = document.getElementById('app');

    fetch('http://localhost:5224/WeatherForecast')
        .then(response => {
            if (!response.ok) {
                throw new Error(`HTTP error! status: ${response.status}`);
            }
            return response.json();
        })
        .then(data => {
            let html = '<ul>';
            data.forEach(item => {
                const date = new Date(item.date).toLocaleDateString();
                html += `<li>${date} — ${item.temperatureC}°C — ${item.summary}</li>`;
            });
            html += '</ul>';
            appDiv.innerHTML = html;
        })
        .catch(error => {
            appDiv.innerHTML = `<p style="color: red">Ошибка: ${error.message}</p>`;
            console.error('Ошибка:', error);
        });
});