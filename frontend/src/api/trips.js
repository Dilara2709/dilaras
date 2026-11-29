
import { mockGetTrips, mockCreateTrip } from './mockTrips.js'

const USE_MOCK = import.meta.env.VITE_USE_MOCK === 'true'

const baseUrl = (
  import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'
).replace(/\/+$/, '')

async function handleError(response, fallbackMessage) {
  const errData = await response.json().catch(() => ({}))

  const validationErrors = errData.errors
    ? Object.values(errData.errors).flat().join(' ')
    : ''

  const messages = {
    401: 'Необходимо войти в систему',
    403: 'Недостаточно прав для выполнения действия',
    429: 'Слишком много запросов'
  }

  throw {
    status: response.status,
    message:
      messages[response.status] ||
      errData.detail ||
      validationErrors ||
      errData.message ||
      errData.title ||
      fallbackMessage
  }
}

export async function getTrips(filters = {}) {
  if (USE_MOCK) {
    const mock = await mockGetTrips()

    if (!mock.ok) {
      throw {
        status: mock.status,
        message: mock.data.message || 'Ошибка сервера'
      }
    }

    return mock.data.filter(item =>
      (!filters.status || item.status === filters.status) &&
      (!filters.carriageId ||
        item.carriageId === Number(filters.carriageId))
    )
  }

  const params = new URLSearchParams()

  if (filters.status) {
    params.set('status', filters.status)
  }

  if (filters.carriageId) {
    params.set('carriageId', filters.carriageId)
  }

  const query = params.toString()

  const url = `${baseUrl}/api/trips${query ? `?${query}` : ''}`

  const response = await fetch(url, {
    credentials: 'include'
  })

  if (!response.ok) {
    await handleError(response, 'Не удалось загрузить список')
  }

  return await response.json()
}

export async function createTrip(body) {
  if (USE_MOCK) {
    const mock = await mockCreateTrip(body)

    if (!mock.ok) {
      throw {
        status: mock.status,
        message: mock.data.message || 'Ошибка сервера'
      }
    }

    return mock.data
  }

  const response = await fetch(`${baseUrl}/api/trips`, {
    method: 'POST',
    credentials: 'include',
    headers: {
      'Content-Type': 'application/json'
    },
    body: JSON.stringify(body)
  })

  if (!response.ok) {
    await handleError(response, 'Не удалось создать поездку')
  }

  return await response.json()
}

export async function assignTrip(id, assigneeUserId) {
  const response = await fetch(
    `${baseUrl}/api/trips/${id}/assignee`,
    {
      method: 'PATCH',
      credentials: 'include',
      headers: {
        'Content-Type': 'application/json'
      },
      body: JSON.stringify({ assigneeUserId })
    }
  )

  if (!response.ok) {
    await handleError(response, 'Не удалось назначить проводника')
  }

  return await response.json()
}

export async function changeTripStatus(id, status) {
  const response = await fetch(
    `${baseUrl}/api/trips/${id}/status`,
    {
      method: 'PATCH',
      credentials: 'include',
      headers: {
        'Content-Type': 'application/json'
      },
      body: JSON.stringify({ status })
    }
  )

  if (!response.ok) {
    await handleError(response, 'Не удалось изменить статус')
  }

  return await response.json()
}
