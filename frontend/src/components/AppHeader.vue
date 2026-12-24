<script setup>
import { useRouter } from 'vue-router'
import { user, roleNames, signOut } from '../session'
import { USE_MOCK } from '../api/http'
import { ref } from 'vue'
const router=useRouter(),message=ref(''),busy=ref(false)
async function logout(){
 if(busy.value)return
 busy.value=true;message.value=''
 try{await signOut();await router.push('/login')}
 catch(e){message.value=e.message}
 finally{busy.value=false}
}
</script>
<template>
 <header class="header">
  <router-link class="brand" to="/">Антракт<small>Билетный отдел</small></router-link>
  <nav class="nav" aria-label="Навигация">
   <router-link v-if="user || USE_MOCK" to="/">Бронирования</router-link>
   <router-link v-if="user?.role==='Administrator' || USE_MOCK" to="/new">Создать бронь</router-link>
   <router-link v-if="!user" to="/login">Вход</router-link>
   <span v-if="user" class="user-label">{{user.login}} · {{roleNames[user.role]}}</span>
   <button v-if="user" class="logout" type="button" :disabled="busy" @click="logout">Выйти</button>
  </nav>
  <p v-if="message" role="alert" class="header-message">{{message}}</p>
 </header>
</template>
