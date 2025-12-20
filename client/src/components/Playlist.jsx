function Playlist({ tracks }) {
  if (tracks.length === 0) return null

  const getTrackId = (url) => {
    if (!url) return null
    const parts = url.split('/')
    return parts[parts.length - 1].split('?')[0]
  }

  return (
    <div style={{ marginTop: '40px', maxWidth: '600px', margin: '40px auto' }}>
      <h2 style={{ textAlign: 'center', marginBottom: '20px' }}>Your Vibe</h2>
      
      <ul className="track-list" style={{ listStyle: 'none', padding: 0 }}>
        {tracks.map((song, index) => {
          const trackId = getTrackId(song.externalUrl)

          return (
            <li key={index} className="track-item" style={{ marginBottom: '15px' }}>
              {trackId ? (
                <iframe 
                  style={{ borderRadius: '12px' }} 
                  src={`https://open.spotify.com/embed/track/${trackId}?utm_source=generator&theme=0`} 
                  width="100%" 
                  height="152" 
                  frameBorder="0" 
                  allowFullScreen="" 
                  allow="autoplay; clipboard-write; encrypted-media; fullscreen; picture-in-picture" 
                  loading="lazy"
                ></iframe>
              ) : (
                <div style={{ display: 'flex', alignItems: 'center', gap: '15px', background: '#181818', padding: '10px', borderRadius: '8px' }}>
                   <img 
                    src={song.imageUrl || "https://cdn-icons-png.flaticon.com/512/461/461238.png"} 
                    alt="Album" 
                    style={{ width: '50px', height: '50px', borderRadius: '4px' }} 
                  />
                  <div>
                    <strong>{song.title || song.name}</strong>
                    <br/>
                    <span style={{ color: '#aaa' }}>{song.artist}</span>
                  </div>
                </div>
              )}
            </li>
          )
        })}
      </ul>
    </div>
  )
}

export default Playlist