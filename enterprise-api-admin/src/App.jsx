import { useEffect, useState } from 'react'

function App() {
  const [products, setProducts] = useState([])

  useEffect(() => {
    fetch('http://localhost:8080/api/v1/products', {
      headers: {
        Authorization: 'Bearer YOUR_TOKEN'
      }
    })
      .then(r => r.json())
      .then(d => setProducts([d]))
  }, [])

  return (
    <div style={{padding: 20}}>
      <h1>Enterprise Admin Dashboard</h1>
      <pre>{JSON.stringify(products, null, 2)}</pre>
    </div>
  )
}

export default App
