// Ponte entre o componente MapaLeaflet (Blazor) e o Leaflet.
// O estado do mapa fica no próprio elemento HTML, para suportar vários mapas na mesma página.

const urlDosBlocos = 'https://tile.openstreetmap.org/{z}/{x}/{y}.png';
const atribuicao = '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>';

export function criar(elemento, componente, latitude, longitude, zoom) {
    const mapa = L.map(elemento).setView([latitude, longitude], zoom);
    L.tileLayer(urlDosBlocos, { maxZoom: 19, attribution: atribuicao }).addTo(mapa);
    const camada = L.layerGroup().addTo(mapa);

    if (componente) {
        mapa.on('click', evento => componente.invokeMethodAsync('AoClicarNoMapa', evento.latlng.lat, evento.latlng.lng));
    }

    elemento.kyraMapa = { mapa, camada };
}

export function definirMarcadores(elemento, marcadores, enquadrar) {
    const estado = elemento.kyraMapa;
    if (!estado) {
        return;
    }

    estado.camada.clearLayers();
    const pontos = marcadores.map(marcador => {
        // textContent evita interpretar o título como HTML.
        const balao = document.createElement('div');
        balao.textContent = marcador.titulo;
        L.marker([marcador.latitude, marcador.longitude]).bindPopup(balao).addTo(estado.camada);
        return [marcador.latitude, marcador.longitude];
    });

    if (enquadrar && pontos.length > 0) {
        estado.mapa.fitBounds(pontos, { maxZoom: 15, padding: [32, 32] });
    }
}

export function destruir(elemento) {
    if (elemento.kyraMapa) {
        elemento.kyraMapa.mapa.remove();
        delete elemento.kyraMapa;
    }
}
