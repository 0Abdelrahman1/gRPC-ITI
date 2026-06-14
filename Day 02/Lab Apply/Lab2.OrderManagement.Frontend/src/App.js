import logo from './logo.svg';
import './App.css';
import { useState } from 'react';
import { OrderServiceClient } from './generated/Order_grpc_web_pb';
import { CreateOrderRequest } from './generated/Order_pb';
// import {TrackingServiceClient} from './generated/tracking_grpc_web_pb';
// import {TrackingMessage, Location} from './generated/tracking_pb';

function App() {

  //const client = new TrackingServiceClient("https://localhost:7238");

  //const sendMessage = function() {

  //   let message = new TrackingMessage();

  //   message.setDeviceid(100);

  //   const location = new Location();
  //   location.setLat(30);
  //   location.setLong(31);
  //   message.setLocation(location);

  //   message.setSpeed(120);

  //   client.sendMessage(message, {}, (err, response) => {

  //     if (err) {
  //       console.error(err);
  //     }
  //     else {
  //       console.log(response.getSuccess());
  //     }

  //   });
  // };

  const client = new OrderServiceClient("http://localhost:5008");

  function createOrder(userId, items)
  {
    
    const request = new CreateOrderRequest();
    request.setUserid(userId);

    request.setItemsList(
      items.map(item => {
        const orderItem = new CreateOrderRequest.Item();
        orderItem.setItemid(item.itemId);
        orderItem.setQuantity(item.quantity);
        return orderItem;
      })
    );


    client.createOrder(request, {}, (err, response) =>
    {
      setLoading(false);

      if (err) {
        console.error(err);

        setResponse({
          success: false,
          message: err.message
        });

        return;
      }

      setResponse({
        success: response.getSuccess(),
        message: response.getMessage()
      });

      if (response.getSuccess()) {
        setUserId('');
        setItems([{ itemId: '', quantity: 1 }]);
      }
    });
  };

  
  const [userId, setUserId] = useState('');
  const [items, setItems] = useState([{ itemId: '', quantity: 1 }]);
  const [response, setResponse] = useState(null);
  const [loading, setLoading] = useState(false);

  const addItem = () => {
    setItems([...items, { itemId: '', quantity: 1 }]);
  };

  const removeItem = (index) => {
    setItems(items.filter((_, i) => i !== index));
  };

  const updateItem = (index, field, value) => {
    const newItems = [...items];
    newItems[index][field] = value;
    setItems(newItems);
  };

  function handleSubmit(e)
  {
    e.preventDefault();

    setLoading(true);
    setResponse(null);

    createOrder(
      parseInt(userId),
      items.map(item => ({
        itemId: parseInt(item.itemId),
        quantity: parseInt(item.quantity)
      }))
    );
  }

  return (
    <div className="App">
      <header className="App-header">
        <h1>📦 Order Management</h1>
        
        <form onSubmit={handleSubmit} style={{ maxWidth: '600px', width: '100%' }}>
          <div style={{ marginBottom: '20px' }}>
            <label>User ID: </label>
            <input 
              type="number" 
              value={userId} 
              onChange={(e) => setUserId(e.target.value)}
              required
              style={{ padding: '8px', fontSize: '16px' }}
            />
          </div>

          <div style={{ marginBottom: '20px', border: '1px solid #ccc', padding: '15px', borderRadius: '5px' }}>
            <h3>Items</h3>
            {items.map((item, index) => (
              <div key={index} style={{ display: 'flex', gap: '10px', marginBottom: '10px' }}>
                <input 
                  type="number" 
                  placeholder="Item ID"
                  value={item.itemId}
                  onChange={(e) => updateItem(index, 'itemId', e.target.value)}
                  required
                  style={{ padding: '8px', flex: 1 }}
                />
                <input 
                  type="number" 
                  placeholder="Quantity"
                  value={item.quantity}
                  onChange={(e) => updateItem(index, 'quantity', e.target.value)}
                  min="1"
                  required
                  style={{ padding: '8px', flex: 1 }}
                />
                <button 
                  type="button" 
                  onClick={() => removeItem(index)}
                  style={{ padding: '8px 15px', background: '#ff6b6b', color: 'white', border: 'none', borderRadius: '5px', cursor: 'pointer' }}
                >
                  Remove
                </button>
              </div>
            ))}
            <button 
              type="button" 
              onClick={addItem}
              style={{ padding: '8px 15px', background: '#51cf66', color: 'white', border: 'none', borderRadius: '5px', cursor: 'pointer', width: '100%' }}
            >
              + Add Item
            </button>
          </div>

          <button 
            type="submit" 
            disabled={loading}
            style={{ 
              padding: '12px', 
              background: '#667eea', 
              color: 'white', 
              border: 'none', 
              borderRadius: '5px', 
              fontSize: '16px', 
              fontWeight: 'bold',
              cursor: 'pointer',
              width: '100%'
            }}
          >
            {loading ? 'Processing...' : 'Place Order'}
          </button>
        </form>

        {response && (
          <div style={{ 
            marginTop: '20px', 
            padding: '15px', 
            borderRadius: '5px',
            background: response.success ? '#d4edda' : '#f8d7da',
            color: response.success ? '#155724' : '#721c24',
            maxWidth: '600px',
            width: '100%'
          }}>
            {response.success ? '✅' : '❌'} {response.message}
          </div>
        )}
      </header>
    </div>
  );
}

export default App;