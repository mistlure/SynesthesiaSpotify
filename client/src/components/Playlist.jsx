function Playlist({ tracks }) {
  if (tracks.length === 0) return null

  return (
    <div style={{ marginTop: '40px' }}>
      <h2 style={{ textAlign: 'center' }}>Your Vibe</h2>
      <ul className="track-list">
        {tracks.map((song, index) => (
          <li key={index} className="track-item">
            <div>
              <strong style={{ display: 'block', fontSize: '1.1em' }}>
                {song.title || song.name}
              </strong>
              <span style={{ color: '#b3b3b3', fontSize: '0.9em' }}>
                {song.artist}
              </span>
            </div>
          </li>
        ))}
      </ul>
    </div>
  )
}
export default Playlist