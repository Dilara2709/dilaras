
<script setup>
import { ref, computed } from 'vue'
import { useRouter } from 'vue-router'
import { currentUser, logout } from '../api/auth.js'

const router = useRouter()
const error = ref('')

const roleName = computed(() => {
  const roles = {
    passenger: 'Пассажир',
    conductor: 'Проводник',
    admin: 'Администратор'
  }

  return roles[currentUser.value?.role] || ''
})

async function handleLogout() {
  error.value = ''

  try {
    await logout()
    await router.push('/login')
  } catch (err) {
    error.value = err.message || 'Ошибка выхода'
  }
}
</script>

<template>
  <header class="app-header">
    <nav>
      <template v-if="currentUser">
        <router-link to="/">
          Поездки
        </router-link>

        <router-link
          v-if="currentUser.role === 'passenger'"
          to="/new"
        >
          Создать поездку
        </router-link>
      </template>

      <router-link v-else to="/login">
        Вход
      </router-link>
    </nav>

    <div v-if="currentUser" class="user-info">
      <span>
        {{ currentUser.fullName }} — {{ roleName }}
      </span>

      <button type="button" @click="handleLogout">
        Выйти
      </button>
    </div>

    <p v-if="error" class="error" role="alert">
      {{ error }}
    </p>
  </header>
</template>

<style scoped>
.app-header {
  padding: 8px 0;
  margin-bottom: 16px;
  border-bottom: 1px solid #ddd;
  display: flex;
  align-items: center;
  justify-content: space-between;
  flex-wrap: wrap;
  gap: 12px;
}

nav {
  display: flex;
  gap: 16px;
}

nav a {
  text-decoration: none;
  color: #1f4b7a;
  font-weight: 500;
}

nav a.router-link-active {
  text-decoration: underline;
  color: #000;
}

.user-info {
  display: flex;
  align-items: center;
  gap: 12px;
  font-size: 14px;
}

.user-info button {
  padding: 6px 12px;
  border: 1px solid #ccc;
  border-radius: 4px;
  background: white;
  cursor: pointer;
}

.error {
  color: #b91c1c;
}
</style>
