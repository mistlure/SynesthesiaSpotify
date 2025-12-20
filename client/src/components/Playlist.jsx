function Playlist({ tracks }) {
  if (tracks.length === 0) return null

  return (
    <div style={{ marginTop: '40px', maxWidth: '600px', margin: '40px auto' }}>
      <h2 style={{ textAlign: 'center', marginBottom: '20px' }}>Your Playlist</h2>
      
      <ul className="track-list">
        {tracks.map((song, index) => {
          const searchQuery = encodeURIComponent(`${song.artist} ${song.title || song.name}`)
          const spotifyUrl = `https://open.spotify.com/search/${searchQuery}`
          
          const imageUrl = song.imageUrl || "https://cdn-icons-png.flaticon.com/512/461/461238.png"

          return (
            <li key={index} className="track-item" style={{ display: 'flex', alignItems: 'center', gap: '15px', padding: '10px' }}>
              
              {}
              <img 
                src={imageUrl} 
                alt="Album Art" 
                style={{ 
                  width: '50px', 
                  height: '50px', 
                  borderRadius: '4px', 
                  objectFit: 'cover',
                  backgroundColor: '#333'
                }} 
              />

              <div style={{ flex: 1, overflow: 'hidden' }}>
                <strong style={{ display: 'block', fontSize: '1rem', whiteSpace: 'nowrap', overflow: 'hidden', textOverflow: 'ellipsis' }}>
                  {song.title || song.name}
                </strong>
                <span style={{ color: '#b3b3b3', fontSize: '0.85rem' }}>
                  {song.artist}
                </span>
              </div>
              
              <a 
                href={spotifyUrl} 
                target="_blank" 
                rel="noopener noreferrer"
                style={{
                  textDecoration: 'none',
                  backgroundColor: '#1DB954',
                  color: 'white',
                  width: '36px',
                  height: '36px',
                  borderRadius: '50%',
                  display: 'flex',
                  alignItems: 'center',
                  justifyContent: 'center',
                  fontSize: '1rem',
                  flexShrink: 0,
                  transition: 'transform 0.2s'
                }}
                onMouseOver={(e) => e.currentTarget.style.transform = 'scale(1.1)'}
                onMouseOut={(e) => e.currentTarget.style.transform = 'scale(1)'}
              >
                ▶
              </a>
            </li>
          )
        })}
      </ul>
    </div>
  )
}

export default Playlist