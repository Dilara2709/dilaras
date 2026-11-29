
import { ref } from 'vue'

import {
  getTrips as apiGetTrips,
  createTrip as apiCreateTrip,
  assignTrip as apiAssignTrip,
  changeTripStatus as apiChangeTripStatus
} from './api/trips.js'

import {
  getCarriages,
  getUsers
} from './api/dictionaries.js'

export const carriages = ref([])
export const passengers = ref([])
export const items = ref([])

let activeFilters = {}

export async function loadDictionaries() {
  const [carriagesData, usersData] = await Promise.all([
    getCarriages(),
    getUsers()
  ])

  carriages.value = carriagesData
  passengers.value = usersData
}

export async function loadTrips(filters = {}) {
  activeFilters = { ...filters }

  const [data] = await Promise.all([
    apiGetTrips(filters),
    loadDictionaries()
  ])

  items.value = data

  return data
}

export async function addTrip(body) {
  const created = await apiCreateTrip(body)

  items.value.unshift(created)

  return created
}

export async function assignTrip(id, assigneeUserId) {
  const updated = await apiAssignTrip(id, assigneeUserId)

  await loadTrips(activeFilters)

  return updated
}

export async function changeTripStatus(id, status) {
  const updated = await apiChangeTripStatus(id, status)

  await loadTrips(activeFilters)

  return updated
}
