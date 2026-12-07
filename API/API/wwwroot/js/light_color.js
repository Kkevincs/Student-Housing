async function showLightOptions() {
    const lights = await GetAllLights();

    const params = new URLSearchParams(location.search);
    const id = params.get("id");
    
    const list = document.getElementById("hue-light");
    list.innerHTML = "";   
    
    if(lights.length !== 0){
        for (const light of lights) { 
            list.innerHTML += ` 
                <option value="${light.id}">${light.metadata.name}</option>`;
        }
        if(id){
            HueWheel.set({ lightId: id });            
        }
        else{
            HueWheel.set({ lightId: lights[0].id });
        }
    }
    else{
        list.innerHTML += ` 
                <option value="">No lights found</option>`;
    }
}
showLightOptions();

document.addEventListener("hue-change", async (event) => {
    const detail = event.detail;

    if(!detail.lightId){
        return; 
    }

    const color = {
        on: detail.on,
        brightness: detail.bri,
        colorX: detail.xy[0],
        colorY: detail.xy[1],
        colorTemperature: detail.ct   
    };

    const result = await SetLightColor(detail.lightId, color);
    if (result == false){
        alert("Could not change the color.");
    }
});