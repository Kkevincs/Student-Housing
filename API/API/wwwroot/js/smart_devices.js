showLights("common-lights", "common-lights-card");

async function showTemperatures() {
    const temperatures = await GetAllTemperatures();

    const list = document.getElementById("common-temperature");
    list.innerHTML = "";   
    
    if(temperatures.length !== 0){
        const card = document.getElementById("common-temperature-card");
        card.hidden = false;

        for (const temperature of temperatures) {  
            let temp = temperature.temperature;
            temp = temp.toFixed(1); 
    
            list.innerHTML += `
                <li class="list__item">
                    <span>${temperature.name}</span> <strong>${temp}°C</strong>
                </li>`;
        }
    }
}

showTemperatures();

const params = new URLSearchParams(location.search);
const hue = params.get("hue");      
if(hue === "denied"){
    const message = document.getElementById("response-message");
    message.textContent = `Connection denied.`;
    message.hidden = false;
}
else if(hue === "connected"){
    const message = document.getElementById("response-message");
    message.textContent = `Connected.`;
    message.hidden = false;
}
else if(hue === "error"){
    const message = document.getElementById("response-message");
    message.textContent = `Error in connection.`;
    message.hidden = false;
}

const connectButton = document.getElementById("connect-hue");

connectButton.addEventListener("click", async () => {

    const hueAddress = await GetHueAddress();

    location.href = hueAddress;
});

async function showHueConnectionStatus() {
    const status = await GetHueAddress();

    const pill = document.getElementById("hue-status");

    if(status){
        pill.textContent = `Hue connected`;
        pill.className = "pill pill--done"; 
        pill.hidden = false;
    }
    else{
        pill.textContent = `Hue not connected`;
        pill.className = "pill pill--declined"; 
        pill.hidden = false;
    }
}

showHueConnectionStatus();