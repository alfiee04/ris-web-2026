<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { signIn } from '../session'
import { USE_MOCK } from '../api/http'
const router=useRouter(),login=ref(''),password=ref(''),error=ref(''),busy=ref(false)
async function submit(){
 if(busy.value)return
 error.value=''
 if(USE_MOCK){error.value='В учебном mock вход не подключён.';return}
 busy.value=true
 try{await signIn(login.value.trim(),password.value);password.value='';await router.push('/')}
 catch(e){error.value=e.status===401?'Неверный логин или пароль.':e.message}
 finally{busy.value=false}
}
</script>
<template>
 <section class="login-layout">
  <div class="login-copy"><p class="eyebrow">Рабочее пространство</p><h1>Вход в систему</h1><p class="muted">Управляйте бронированиями и оформлением билетов на мероприятия площадки.</p><div class="login-rule"></div><p class="muted small">Только для сотрудников билетного отдела.</p></div>
  <form class="panel form-panel login-form" @submit.prevent="submit">
   <h2>Учётная запись</h2>
   <div class="field"><label for="login">Логин</label><input id="login" v-model="login" required autocomplete="username" placeholder="Введите логин"></div>
   <div class="field"><label for="password">Пароль</label><input id="password" v-model="password" type="password" required autocomplete="current-password" placeholder="Введите пароль"></div>
   <p v-if="error" class="alert" role="alert">{{error}}</p>
   <button class="primary" :disabled="busy">{{busy?'Входим…':'Войти'}}</button>
   <p class="hint">Учебные логины: admin, cashier, cashier2, manager. Пароль задаётся локально при первом запуске.</p>
  </form>
 </section>
</template>
