function ImageUploader({ onImageSelected, isLoading }) {
  const handleFile = (e) => {
    if (e.target.files && e.target.files[0]) {
      onImageSelected(e.target.files[0])
    }
  }

  return (
    <div className="upload-box">
      <input 
        type="file" 
        accept="image/*" 
        onChange={handleFile}
        disabled={isLoading}
        style={{ color: 'white' }}
      />
      {isLoading && <p style={{ color: '#1DB954', marginTop: '10px' }}>Generating...</p>}
    </div>
  )
}
export default ImageUploader