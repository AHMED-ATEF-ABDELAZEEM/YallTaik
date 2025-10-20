# YallaTalk API Documentation

**Base URL:** `https://your-api-domain.com` or `http://localhost:5000` (development)

**Version:** 1.0  
**Last Updated:** October 20, 2025

---

## Table of Contents
1. [Authentication](#authentication)
   - [Login](#1-login)
   - [Register](#2-register)
   - [Refresh Token](#3-refresh-token)
2. [Chat Endpoints](#chat-endpoints)
   - [Get User Chats](#4-get-user-chats)
   - [Discover New Users](#5-discover-new-users)
   - [Get Chat Content](#6-get-chat-content)
3. [Message Endpoints](#message-endpoints)
   - [Send Message](#7-send-message)
4. [Data Models](#data-models)
5. [Error Handling](#error-handling)
6. [Usage Examples](#usage-examples)

---

## Authentication

All endpoints except login, register, and refresh token require a JWT Bearer token in the Authorization header.

**Header Format:**
```
Authorization: Bearer <your-jwt-token>
```

---

### 1. Login

**Endpoint:** `POST /Auth/login`

**Description:** Authenticate user and receive access token and refresh token.

**Authentication Required:** No

**Request Body:**
```json
{
  "email": "user@example.com",
  "password": "YourPassword123!"
}
```

**Success Response (200 OK):**
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "email": "user@example.com",
  "firstName": "John",
  "lastName": "Doe",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxMjM0NTY3ODkwIiwibmFtZSI6IkpvaG4gRG9lIiwiaWF0IjoxNTE2MjM5MDIyfQ.SflKxwRJSMeKKF2QT4fwpMeJf36POk6yJV_adQssw5c",
  "expireIn": 3600,
  "refreshToken": "a3f2d8b5-1c4e-4b7a-8f9d-2e1c3b4a5d6f",
  "refreshTokenExpiration": "2025-10-27T10:30:00Z"
}
```

**Error Response (400 Bad Request):**
```json
{
  "code": "Auth.InvalidCredentials",
  "description": "Invalid email or password"
}
```

**Notes:**
- `expireIn` is in seconds (default: 3600 = 1 hour)
- `refreshTokenExpiration` is in ISO 8601 format
- Store both tokens securely for subsequent requests

---

### 2. Register

**Endpoint:** `POST /Auth/register`

**Description:** Register a new user account. Email confirmation will be required.

**Authentication Required:** No

**Request Body:**
```json
{
  "firstName": "John",
  "lastName": "Doe",
  "email": "newuser@example.com",
  "password": "SecurePass123!"
}
```

**Success Response (200 OK):**
```
Empty body - Registration successful
```

**Error Response (400 Bad Request):**
```json
{
  "code": "User.DuplicateEmail",
  "description": "Email is already registered"
}
```

**Validation Rules:**
- `firstName`: Required, min 2 characters, max 50 characters
- `lastName`: Required, min 2 characters, max 50 characters
- `email`: Required, valid email format
- `password`: Required, min 8 characters, must contain uppercase, lowercase, number, and special character

**Notes:**
- After registration, user will receive an email confirmation link
- User cannot login until email is confirmed
- Check your spam folder if confirmation email is not received

---

### 3. Refresh Token

**Endpoint:** `POST /Auth/refresh`

**Description:** Get a new access token using the refresh token.

**Authentication Required:** No (but requires valid refresh token)

**Request Body:**
```json
{
  "token": "expired-or-current-jwt-token",
  "refreshToken": "a3f2d8b5-1c4e-4b7a-8f9d-2e1c3b4a5d6f"
}
```

**Success Response (200 OK):**
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "email": "user@example.com",
  "firstName": "John",
  "lastName": "Doe",
  "token": "new-jwt-access-token",
  "expireIn": 3600,
  "refreshToken": "new-refresh-token",
  "refreshTokenExpiration": "2025-10-27T10:30:00Z"
}
```

**Error Response (400 Bad Request):**
```json
{
  "code": "Token.InvalidToken",
  "description": "Invalid or expired refresh token"
}
```

**Notes:**
- Both old token and refresh token are required
- Returns a new token pair (new access token and new refresh token)
- Old refresh token is automatically revoked
- Implement automatic token refresh before expiration for better UX

---

## Chat Endpoints

All chat endpoints require authentication (Bearer token).

---

### 4. Get User Chats

**Endpoint:** `GET /Chats/users`

**Description:** Get list of all users you have existing chats with, including last message and unread count. Results are ordered by most recent message first.

**Authentication Required:** Yes

**Headers:**
```
Authorization: Bearer <your-jwt-token>
```

**Success Response (200 OK):**
```json
[
  {
    "id": "user-id-1",
    "fullName": "Alice Johnson",
    "imageProfileUrl": "/ImageProfile/alice-profile.jpg",
    "lastMessage": "Hey, how are you?",
    "unreadCount": 3
  },
  {
    "id": "user-id-2",
    "fullName": "Bob Smith",
    "imageProfileUrl": null,
    "lastMessage": "See you tomorrow!",
    "unreadCount": 0
  },
  {
    "id": "user-id-3",
    "fullName": "Carol White",
    "imageProfileUrl": "/ImageProfile/carol-profile.jpg",
    "lastMessage": "Thanks!",
    "unreadCount": 1
  }
]
```

**Error Response (401 Unauthorized):**
```json
{
  "message": "Unauthorized"
}
```

**Response Fields:**
- `id`: User unique identifier
- `fullName`: User's first name + last name
- `imageProfileUrl`: Relative path to profile image (null if no image)
- `lastMessage`: Content of the most recent message in the chat
- `unreadCount`: Number of unread messages from this user

**Notes:**
- Returns empty array `[]` if no chats exist
- Ordered by most recent message first, then by user's full name
- `imageProfileUrl` needs to be prepended with base URL to display images

---

### 5. Discover New Users

**Endpoint:** `GET /Chats/users/discover`

**Description:** Get list of users you haven't started a chat with yet. Use this to discover new contacts to message.

**Authentication Required:** Yes

**Headers:**
```
Authorization: Bearer <your-jwt-token>
```

**Success Response (200 OK):**
```json
[
  {
    "id": "user-id-4",
    "fullName": "Charlie Brown",
    "imageProfileUrl": "/ImageProfile/charlie-profile.jpg"
  },
  {
    "id": "user-id-5",
    "fullName": "Diana Prince",
    "imageProfileUrl": null
  },
  {
    "id": "user-id-6",
    "fullName": "Ethan Hunt",
    "imageProfileUrl": "/ImageProfile/ethan-profile.jpg"
  }
]
```

**Error Response (401 Unauthorized):**
```json
{
  "message": "Unauthorized"
}
```

**Response Fields:**
- `id`: User unique identifier
- `fullName`: User's first name + last name
- `imageProfileUrl`: Relative path to profile image (null if no image)

**Notes:**
- Excludes current user and users with existing chats
- Ordered alphabetically by first name, then last name
- Returns empty array `[]` if no new users available
- Perfect for "Start New Chat" or "Discover" screen

---

### 6. Get Chat Content

**Endpoint:** `GET /Chats/{receiverId}`

**Description:** Get chat conversation with a specific user, including their profile information and all message history.

**Authentication Required:** Yes

**URL Parameters:**
- `receiverId` (string, required): The ID of the user you want to chat with

**Headers:**
```
Authorization: Bearer <your-jwt-token>
```

**Example Request:**
```
GET /Chats/3fa85f64-5717-4562-b3fc-2c963f66afa6
```

**Success Response (200 OK):**
```json
{
  "receiver": {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "fullName": "Alice Johnson",
    "imageProfileUrl": "/ImageProfile/alice-profile.jpg"
  },
  "messages": [
    {
      "id": 1,
      "senderId": "current-user-id",
      "content": "Hello!",
      "timeSent": "10:30:00",
      "isMine": true,
      "status": 2
    },
    {
      "id": 2,
      "senderId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "content": "Hey, how are you?",
      "timeSent": "10:32:15",
      "isMine": false,
      "status": 0
    },
    {
      "id": 3,
      "senderId": "current-user-id",
      "content": "I'm doing great, thanks!",
      "timeSent": "10:35:20",
      "isMine": true,
      "status": 1
    }
  ]
}
```

**Success Response (Empty Chat - 200 OK):**
```json
{
  "receiver": {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "fullName": "Bob Smith",
    "imageProfileUrl": null
  },
  "messages": []
}
```

**Error Response (400 Bad Request - Invalid User):**
```json
{
  "receiver": null,
  "messages": []
}
```

**Response Fields:**

**Receiver Object:**
- `id`: Receiver's user ID
- `fullName`: Receiver's full name
- `imageProfileUrl`: Profile image path (null if no image)

**Message Object:**
- `id`: Message unique identifier
- `senderId`: ID of user who sent the message
- `content`: Message text content
- `timeSent`: Time in format "HH:mm:ss" (24-hour format)
- `isMine`: true if you sent it, false if received
- `status`: Message delivery status (see below)

**Message Status Values:**
- `0` = Sent (message sent but not delivered)
- `1` = Delivered (message delivered to recipient's device)
- `2` = Read (message read by recipient)

**Notes:**
- Messages are ordered chronologically (oldest first)
- If chat doesn't exist yet, messages array will be empty
- Can be used to start a new chat with any user
- `timeSent` only includes time, not date (for grouping by date on frontend)

---

## Message Endpoints

---

### 7. Send Message

**Endpoint:** `POST /Messages`

**Description:** Send a new message to a user. Creates a new chat automatically if one doesn't exist.

**Authentication Required:** Yes

**Headers:**
```
Authorization: Bearer <your-jwt-token>
Content-Type: application/json
```

**Request Body:**
```json
{
  "receiverId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "content": "Hello, how are you doing?"
}
```

**Success Response (204 No Content):**
```
Empty body - Message sent successfully
```

**Error Response (400 Bad Request):**
```json
{
  "code": "Message.InvalidReceiver",
  "description": "Receiver not found"
}
```

**Validation Rules:**
- `receiverId`: Required, must be a valid user ID
- `content`: Required, max length 2000 characters, cannot be empty or whitespace

**Notes:**
- Message is initially created with `Sent` status (0)
- If no chat exists, a new private chat is automatically created
- Returns 204 (No Content) on success - no response body
- For real-time delivery, integrate with SignalR (see SignalR documentation)
- Frontend should optimistically add message to UI before server confirmation

---

## Data Models

### TypeScript Type Definitions

```typescript
// Authentication
interface LoginRequest {
  email: string;
  password: string;
}

interface RegisterRequest {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
}

interface RefreshTokenRequest {
  token: string;
  refreshToken: string;
}

interface AuthResponse {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  token: string;
  expireIn: number;
  refreshToken: string;
  refreshTokenExpiration: string; // ISO 8601 datetime
}

// Chat
interface ChatListUserResponse {
  id: string;
  fullName: string;
  imageProfileUrl: string | null;
  lastMessage: string;
  unreadCount: number;
}

interface UserResponse {
  id: string;
  fullName: string;
  imageProfileUrl: string | null;
}

interface ChatContentResponse {
  receiver: UserResponse | null;
  messages: MessageResponse[];
}

interface MessageResponse {
  id: number;
  senderId: string;
  content: string;
  timeSent: string; // Format: "HH:mm:ss"
  isMine: boolean;
  status: MessageDeliveryStatus;
}

enum MessageDeliveryStatus {
  Sent = 0,
  Delivered = 1,
  Read = 2
}

// Message
interface SendMessageRequest {
  receiverId: string;
  content: string;
}
```

---

## Error Handling

### Error Response Format
```json
{
  "code": "ErrorCode.Identifier",
  "description": "Human readable error message"
}
```

### Common Error Codes

| Code | Description | HTTP Status |
|------|-------------|-------------|
| `Auth.InvalidCredentials` | Invalid email or password | 400 |
| `User.DuplicateEmail` | Email already registered | 400 |
| `Token.InvalidToken` | Invalid or expired refresh token | 400 |
| `Message.InvalidReceiver` | Receiver user not found | 400 |
| `Validation.Failed` | Request validation failed | 400 |

### HTTP Status Codes

- `200 OK` - Request successful with data returned
- `204 No Content` - Request successful, no data returned
- `400 Bad Request` - Validation error or invalid request
- `401 Unauthorized` - Missing or invalid authentication token
- `404 Not Found` - Resource not found
- `500 Internal Server Error` - Server error

### Handling 401 Unauthorized

When you receive a 401 error:
1. Try refreshing the access token using refresh token
2. If refresh fails, redirect user to login page
3. Clear stored tokens

---

## Usage Examples

### JavaScript/TypeScript Integration

#### 1. Login
```javascript
async function login(email, password) {
  try {
    const response = await fetch('http://localhost:5000/Auth/login', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify({ email, password }),
    });

    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.description);
    }

    const authData = await response.json();
    
    // Store tokens securely
    localStorage.setItem('accessToken', authData.token);
    localStorage.setItem('refreshToken', authData.refreshToken);
    localStorage.setItem('tokenExpiration', authData.refreshTokenExpiration);
    
    return authData;
  } catch (error) {
    console.error('Login failed:', error);
    throw error;
  }
}
```

#### 2. Register
```javascript
async function register(firstName, lastName, email, password) {
  try {
    const response = await fetch('http://localhost:5000/Auth/register', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify({
        firstName,
        lastName,
        email,
        password,
      }),
    });

    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.description);
    }

    // Registration successful - inform user to check email
    return true;
  } catch (error) {
    console.error('Registration failed:', error);
    throw error;
  }
}
```

#### 3. Refresh Token
```javascript
async function refreshAccessToken() {
  const token = localStorage.getItem('accessToken');
  const refreshToken = localStorage.getItem('refreshToken');
  
  try {
    const response = await fetch('http://localhost:5000/Auth/refresh', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify({ token, refreshToken }),
    });

    if (!response.ok) {
      // Refresh token expired - redirect to login
      localStorage.clear();
      window.location.href = '/login';
      return null;
    }

    const authData = await response.json();
    
    // Update stored tokens
    localStorage.setItem('accessToken', authData.token);
    localStorage.setItem('refreshToken', authData.refreshToken);
    localStorage.setItem('tokenExpiration', authData.refreshTokenExpiration);
    
    return authData;
  } catch (error) {
    console.error('Token refresh failed:', error);
    localStorage.clear();
    window.location.href = '/login';
    return null;
  }
}
```

#### 4. Get User Chats
```javascript
async function getUserChats() {
  const token = localStorage.getItem('accessToken');
  
  try {
    const response = await fetch('http://localhost:5000/Chats/users', {
      method: 'GET',
      headers: {
        'Authorization': `Bearer ${token}`,
      },
    });

    if (response.status === 401) {
      // Token expired - refresh it
      await refreshAccessToken();
      return getUserChats(); // Retry
    }

    if (!response.ok) {
      throw new Error('Failed to fetch chats');
    }

    const chats = await response.json();
    return chats;
  } catch (error) {
    console.error('Failed to get user chats:', error);
    throw error;
  }
}
```

#### 5. Discover New Users
```javascript
async function discoverNewUsers() {
  const token = localStorage.getItem('accessToken');
  
  try {
    const response = await fetch('http://localhost:5000/Chats/users/discover', {
      method: 'GET',
      headers: {
        'Authorization': `Bearer ${token}`,
      },
    });

    if (response.status === 401) {
      await refreshAccessToken();
      return discoverNewUsers(); // Retry
    }

    if (!response.ok) {
      throw new Error('Failed to discover users');
    }

    const users = await response.json();
    return users;
  } catch (error) {
    console.error('Failed to discover users:', error);
    throw error;
  }
}
```

#### 6. Get Chat Content
```javascript
async function getChatContent(receiverId) {
  const token = localStorage.getItem('accessToken');
  
  try {
    const response = await fetch(`http://localhost:5000/Chats/${receiverId}`, {
      method: 'GET',
      headers: {
        'Authorization': `Bearer ${token}`,
      },
    });

    if (response.status === 401) {
      await refreshAccessToken();
      return getChatContent(receiverId); // Retry
    }

    if (!response.ok) {
      throw new Error('Failed to fetch chat content');
    }

    const chatContent = await response.json();
    return chatContent;
  } catch (error) {
    console.error('Failed to get chat content:', error);
    throw error;
  }
}
```

#### 7. Send Message
```javascript
async function sendMessage(receiverId, content) {
  const token = localStorage.getItem('accessToken');
  
  try {
    const response = await fetch('http://localhost:5000/Messages', {
      method: 'POST',
      headers: {
        'Authorization': `Bearer ${token}`,
        'Content-Type': 'application/json',
      },
      body: JSON.stringify({
        receiverId,
        content,
      }),
    });

    if (response.status === 401) {
      await refreshAccessToken();
      return sendMessage(receiverId, content); // Retry
    }

    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.description);
    }

    // Success - 204 No Content
    return true;
  } catch (error) {
    console.error('Failed to send message:', error);
    throw error;
  }
}
```

#### Complete API Service Class
```typescript
class YallaTalkAPI {
  private baseURL = 'http://localhost:5000';
  
  private async request(endpoint: string, options: RequestInit = {}) {
    const token = localStorage.getItem('accessToken');
    
    const headers: HeadersInit = {
      'Content-Type': 'application/json',
      ...options.headers,
    };
    
    if (token && !endpoint.includes('/Auth/')) {
      headers['Authorization'] = `Bearer ${token}`;
    }
    
    const response = await fetch(`${this.baseURL}${endpoint}`, {
      ...options,
      headers,
    });
    
    if (response.status === 401) {
      const refreshed = await this.refreshToken();
      if (refreshed) {
        // Retry with new token
        headers['Authorization'] = `Bearer ${localStorage.getItem('accessToken')}`;
        return fetch(`${this.baseURL}${endpoint}`, {
          ...options,
          headers,
        });
      }
    }
    
    return response;
  }
  
  // Auth
  async login(email: string, password: string) {
    const response = await this.request('/Auth/login', {
      method: 'POST',
      body: JSON.stringify({ email, password }),
    });
    
    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.description);
    }
    
    const data = await response.json();
    localStorage.setItem('accessToken', data.token);
    localStorage.setItem('refreshToken', data.refreshToken);
    return data;
  }
  
  async register(firstName: string, lastName: string, email: string, password: string) {
    const response = await this.request('/Auth/register', {
      method: 'POST',
      body: JSON.stringify({ firstName, lastName, email, password }),
    });
    
    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.description);
    }
  }
  
  async refreshToken() {
    const token = localStorage.getItem('accessToken');
    const refreshToken = localStorage.getItem('refreshToken');
    
    const response = await fetch(`${this.baseURL}/Auth/refresh`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ token, refreshToken }),
    });
    
    if (!response.ok) {
      localStorage.clear();
      return false;
    }
    
    const data = await response.json();
    localStorage.setItem('accessToken', data.token);
    localStorage.setItem('refreshToken', data.refreshToken);
    return true;
  }
  
  // Chats
  async getUserChats() {
    const response = await this.request('/Chats/users');
    return response.json();
  }
  
  async discoverNewUsers() {
    const response = await this.request('/Chats/users/discover');
    return response.json();
  }
  
  async getChatContent(receiverId: string) {
    const response = await this.request(`/Chats/${receiverId}`);
    return response.json();
  }
  
  // Messages
  async sendMessage(receiverId: string, content: string) {
    const response = await this.request('/Messages', {
      method: 'POST',
      body: JSON.stringify({ receiverId, content }),
    });
    
    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.description);
    }
  }
}

// Usage
const api = new YallaTalkAPI();

// Login
await api.login('user@example.com', 'password123');

// Get chats
const chats = await api.getUserChats();

// Send message
await api.sendMessage('user-id', 'Hello!');
```

---

## Best Practices

### 1. Token Management
- Store tokens securely (use httpOnly cookies in production)
- Implement automatic token refresh before expiration
- Clear all tokens on logout
- Handle 401 errors gracefully with token refresh

### 2. Error Handling
- Always display user-friendly error messages from `description` field
- Log technical errors for debugging
- Implement retry logic for network failures
- Show loading states during async operations

### 3. Image Handling
- Prepend base URL to `imageProfileUrl` values
- Handle `null` image URLs with default avatars
- Implement lazy loading for profile images
- Cache images to improve performance

### 4. Message Status Display
```javascript
function getStatusIcon(status) {
  switch(status) {
    case 0: return '✓';   // Sent (single checkmark)
    case 1: return '✓✓';  // Delivered (double checkmark)
    case 2: return '✓✓';  // Read (double checkmark, blue color)
  }
}
```

### 5. Real-time Updates
- Integrate SignalR for real-time message delivery
- Update message status in real-time
- Show typing indicators
- Handle reconnection gracefully

### 6. Offline Support
- Queue messages when offline
- Send queued messages when connection restored
- Show offline status to user
- Cache chat data for offline viewing

---

## Rate Limiting

- Authentication endpoints have IP-based rate limiting
- Excessive requests may result in temporary blocks
- Implement exponential backoff for failed requests

---

## Support & Contact

- **Developer:** AHMED-ATEF-ABDELAZEEM
- **Repository:** [Auth-Api](https://github.com/AHMED-ATEF-ABDELAZEEM/Auth-Api)
- **Project:** YallaTalk Chat Application

---

**Last Updated:** October 20, 2025  
**API Version:** 1.0

