import { ref } from 'vue'

const baseUrl = (
  import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'
).replace(/\/+$/, '')

export const currentUser = ref(null)

export async function login(login, password) {
  const response = await fetch(`${baseUrl}/api/auth/login`, {
    method: 'POST',
    credentials: 'include',
    headers: {
      'Content-Type': 'application/json'
    },
    body: JSON.stringify({ login, password })
  })

  if (response.status === 401) {
    throw new Error('Неверный логин или пароль')
  }

  if (response.status === 429) {
    throw new Error('Слишком много попыток. Повторите через минуту.')
  }

  if (!response.ok) {
    throw new Error('Не удалось выполнить вход')
  }

  currentUser.value = await response.json()
  return currentUser.value
}

export async function getCurrentUser() {
  const response = await fetch(`${baseUrl}/api/auth/me`, {
    credentials: 'include'
  })

  if (response.status === 401) {
    currentUser.value = null
    return null
  }

  if (!response.ok) {
    throw new Error('Не удалось проверить авторизацию')
  }

  currentUser.value = await response.json()
  return currentUser.value
}

export async function logout() {
  const response = await fetch(`${baseUrl}/api/auth/logout`, {
    method: 'POST',
    credentials: 'include'
  })

  if (!response.ok && response.status !== 401) {
    throw new Error('Не удалось выйти из аккаунта')
  }

  currentUser.value = null
}