import { useState } from 'react'
import Header from './components/Header'
import ImageUploader from './components/ImageUploader'
import Playlist from './components/Playlist'
import './index.css'

function App() {
  const [playlist, setPlaylist] = useState([])
  const [loading, setLoading] = useState(false)

  const generateMusic = async (file) => {
    setLoading(true)
    setPlaylist([])

    try {
      const formData = new FormData()
      formData.append('file', file)

      const response = await fetch('https://localhost:32775/api/Music/generate', {
        method: 'POST',
        body: formData
      })

      if (response.ok) {
        const result = await response.json()
        setPlaylist(result.playlist)
      } else {
        alert("Server Error: " + response.status)
      }
    } catch (error) {
      console.error(error)
      alert("Connection Failed. Is the backend running?")
    } finally {
      setLoading(false)
    }
  }

  return (
    <div style={{ maxWidth: '800px', margin: '0 auto', padding: '40px 20px' }}>
      <Header />
      <ImageUploader onImageSelected={generateMusic} isLoading={loading} />
      <Playlist tracks={playlist} />
    </div>
  )
}

export default App