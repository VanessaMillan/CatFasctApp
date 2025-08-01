import { useEffect, useState } from 'react';
import './App.css';

function App() {
  const [fact, setFact] = useState('');
  const [gifUrl, setGifUrl] = useState('');
  const [tab, setTab] = useState('actual');
  const [history, setHistory] = useState([]);

  useEffect(() => {
    obtenerNuevoDato();
  }, []);

 const obtenerNuevoDato = async () => {
  try {
    const response = await fetch('http://localhost:5052/api/Gif/GenerarGif');

    if (!response.ok) throw new Error(`HTTP error! status: ${response.status}`);

    const data = await response.json();

    // Asegurarse de que value está presente
    if (!data.value) throw new Error("Respuesta inválida: falta 'value'");

    console.log("🐱 Cat Fact:", data.value);

    setFact(data.value.fact);
    setGifUrl(data.value.gifUrl); // descomenta si usas el gif directamente

  } catch (error) {
    console.error('❌ Error:', error);
  }
};

  const obtenerHistorial = async () => {
    try {
      const response = await fetch('http://localhost:5052/api/History/ConsultarHistory');
      const data = await response.json();
      setHistory(data.value);
    } catch (error) {
      console.error('❌ Error al cargar historial:', error);
    }
  };

  const cambiarTab = (nuevaTab) => {
    setTab(nuevaTab);
    if (nuevaTab === 'historial') {
      obtenerHistorial();
    }
  };

  return (
    <div className="App">
      <div className="tabs">
        <button onClick={() => cambiarTab('actual')}>🐱 Resultado actual</button>
        <button onClick={() => cambiarTab('historial')}>📜 Historial</button>
      </div>

      {tab === 'actual' && (
        <div className="contenido">
          {gifUrl && <img src={gifUrl} alt="Gato" style={{ maxWidth: '300px' }} />}
          <p className="cat-fact">{fact}</p>
          <button onClick={obtenerNuevoDato}>🔄 Refrescar solo GIF</button>
        </div>
      )}

      {tab === 'historial' && (
        <div className="contenido">
          <table>
            <thead>
              <tr>
                <th>Fecha</th>
                <th>Texto</th>
                <th>Palabras clave</th>
                <th>GIF</th>
              </tr>
            </thead>
            <tbody>
              {history.map((item, idx) => (
                <tr key={idx}>
                  <td>{new Date(item.searchDate).toLocaleString()}</td>
                  <td>{item.factText}</td>
                  <td>{item.queryWords}</td>
                  <td>
                    <a href={item.gifUrl} target="_blank" rel="noopener noreferrer">
                    <td>
                      <img src={item.gifUrl} alt="GIF" style={{ maxWidth: '120px', maxHeight: '120px', objectFit: 'cover' }} />
                    </td>
                    </a>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}

export default App;
