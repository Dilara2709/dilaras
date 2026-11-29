
<script setup>
import { ref, computed } from 'vue'
import { currentUser } from '../api/auth.js'
import {
  assignTrip,
  changeTripStatus
} from '../tripsStore.js'

const props = defineProps({
  items: {
    type: Array,
    required: true
  },
  carriages: {
    type: Array,
    required: true
  },
  passengers: {
    type: Array,
    required: true
  }
})

const selectedConductors = ref({})
const error = ref('')
const success = ref('')
const busy = ref(false)

const conductors = computed(() =>
  props.passengers.filter(u => u.role === 'conductor')
)

function carriageName(id, carriages) {
  const found = carriages.find(c => c.id === id)
  return found ? found.name : '—'
}

function isQuietCarriage(id, carriages) {
  const found = carriages.find(c => c.id === id)
  return found?.type === 'quiet'
}

function conductorName(id, users) {
  if (id == null) return '—'

  const found = users.find(u => u.id === id)

  if (!found) return `Пользователь #${id}`

  if (found.role !== 'conductor') {
    return 'Некорректное назначение'
  }

  return found.fullName
}

function formatDate(value) {
  if (!value) return '—'

  const date = new Date(value)

  if (Number.isNaN(date.getTime())) {
    return '—'
  }

  return date.toLocaleString('ru-RU', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit'
  })
}

function canAssign(item) {
  return currentUser.value?.role === 'admin' &&
    ['New', 'InProgress'].includes(item.status)
}

function canCancel(item) {
  return currentUser.value?.role === 'passenger' &&
    item.createdByUserId === currentUser.value.id &&
    item.status === 'New'
}

function canStart(item) {
  return currentUser.value?.role === 'conductor' &&
    item.assigneeUserId === currentUser.value.id &&
    item.status === 'New'
}

function canClose(item) {
  return currentUser.value?.role === 'conductor' &&
    item.assigneeUserId === currentUser.value.id &&
    item.status === 'InProgress'
}

async function handleAssign(item) {
  error.value = ''
  success.value = ''

  const conductorId = Number(
    selectedConductors.value[item.id]
  )

  if (!conductorId) {
    error.value = 'Выберите проводника'
    return
  }

  busy.value = true

  try {
    await assignTrip(item.id, conductorId)
    success.value = 'Проводник успешно назначен'
  } catch (err) {
    error.value = err.message || 'Ошибка назначения'
  } finally {
    busy.value = false
  }
}

async function handleStatus(item, status) {
  error.value = ''
  success.value = ''
  busy.value = true

  try {
    await changeTripStatus(item.id, status)
    success.value = 'Статус успешно изменён'
  } catch (err) {
    error.value = err.message || 'Ошибка изменения статуса'
  } finally {
    busy.value = false
  }
}
</script>

<template>
  <p v-if="error" class="error" role="alert">
    {{ error }}
  </p>

  <p v-if="success" class="success" role="status">
    {{ success }}
  </p>

  <div class="table-wrapper">
    <table>
      <thead>
        <tr>
          <th>Номер поездки</th>
          <th>Маршрут</th>
          <th>Вагон</th>
          <th>Тихий</th>
          <th>Проводник</th>
          <th>Статус</th>
          <th>Дата создания</th>
          <th>Действия</th>
        </tr>
      </thead>

      <tbody>
        <tr v-for="item in items" :key="item.id">
          <td>{{ item.number }}</td>

          <td>{{ item.title }}</td>

          <td>
            {{ carriageName(item.carriageId, carriages) }}
          </td>

          <td>
            {{ isQuietCarriage(item.carriageId, carriages)
              ? 'Да'
              : 'Нет' }}
          </td>

          <td>
            {{ conductorName(item.assigneeUserId, passengers) }}
          </td>

          <td>{{ item.status }}</td>

          <td>{{ formatDate(item.createdAt) }}</td>

          <td class="actions">
            <template v-if="canAssign(item)">
              <select
                v-model="selectedConductors[item.id]"
                :disabled="busy"
              >
                <option disabled value="">
                  Выберите проводника
                </option>

                <option
                  v-for="conductor in conductors"
                  :key="conductor.id"
                  :value="conductor.id"
                >
                  {{ conductor.fullName }}
                </option>
              </select>

              <button
                type="button"
                :disabled="busy || !selectedConductors[item.id]"
                @click="handleAssign(item)"
              >
                Назначить
              </button>
            </template>

            <button
              v-else-if="canCancel(item)"
              type="button"
              :disabled="busy"
              @click="handleStatus(item, 'Cancelled')"
            >
              Отменить
            </button>

            <button
              v-else-if="canStart(item)"
              type="button"
              :disabled="busy"
              @click="handleStatus(item, 'InProgress')"
            >
              Начать
            </button>

            <button
              v-else-if="canClose(item)"
              type="button"
              :disabled="busy"
              @click="handleStatus(item, 'Closed')"
            >
              Завершить
            </button>

            <span v-else>—</span>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<style scoped>
.table-wrapper {
  overflow-x: auto;
}

table {
  border-collapse: collapse;
  width: 100%;
}

th,
td {
  border: 1px solid #ccc;
  padding: 6px 10px;
  text-align: left;
}

th {
  background: #f5f5f5;
}

.actions {
  min-width: 140px;
}

.actions select,
.actions button {
  padding: 6px;
  margin: 3px 0;
  border: 1px solid #ccc;
  border-radius: 4px;
  background: white;
  max-width: 180px;
}

.actions button {
  cursor: pointer;
}

.actions button:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.error {
  color: #b91c1c;
}

.success {
  color: #15803d;
}
</style>