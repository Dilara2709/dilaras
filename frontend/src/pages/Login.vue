
<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { login } from '../api/auth.js'

const router = useRouter()

const loginValue = ref('')
const password = ref('')
const error = ref('')
const loading = ref(false)

async function handleLogin() {
  error.value = ''
  loading.value = true

  try {
    await login(loginValue.value.trim(), password.value)
    password.value = ''
    await router.push('/')
  } catch (err) {
    error.value = err.message || 'Ошибка авторизации'
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <main>
    <h2>Вход в «РЖД Соседи»</h2>

    <p class="hint">
      Введите логин и пароль для входа в систему.
    </p>

    <form @submit.prevent="handleLogin">
      <label>
        Логин
        <input
          v-model="loginValue"
          name="login"
          autocomplete="username"
          required
          autofocus
        />
      </label>

      <label>
        Пароль
        <input
          v-model="password"
          type="password"
          name="password"
          autocomplete="current-password"
          required
        />
      </label>

      <p v-if="error" class="error" role="alert">
        {{ error }}
      </p>

      <button type="submit" :disabled="loading">
        {{ loading ? 'Вход...' : 'Войти' }}
      </button>
    </form>
  </main>
</template>

<style scoped>
.hint {
  color: #555;
  font-size: 14px;
  margin: 4px 0 16px;
}

label {
  display: block;
  margin-bottom: 12px;
}

input {
  display: block;
  width: 100%;
  max-width: 400px;
  padding: 6px;
  margin-top: 4px;
  box-sizing: border-box;
}

form button[type='submit'] {
  margin-top: 8px;
}

.error {
  color: #b91c1c;
  font-size: 14px;
}

button:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}
</style>
