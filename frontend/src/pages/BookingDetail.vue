<script setup>
import { onMounted,ref,computed } from 'vue'
import { useRoute } from 'vue-router'
import { getBooking,getEvents,getCashiers,assignBooking,setBookingStatus } from '../api/bookings'
import { user } from '../session'
const route=useRoute(),id=Number(route.params.id),booking=ref(null),events=ref([]),cashiers=ref([]),selected=ref(''),loading=ref(true),busy=ref(false),error=ref(''),notice=ref('')
const names={New:'Новая бронь',InProgress:'В обработке',Closed:'Билеты оформлены',Cancelled:'Отменена'}
const isAdmin=computed(()=>user.value?.role==='Administrator')
const canMove=computed(()=>user.value?.role==='Cashier'&&user.value?.id===booking.value?.assigneeUserId)
const eventName=computed(()=>events.value.find(e=>e.id===booking.value?.eventId)?.name || 'Мероприятие')
const transitions=computed(()=>booking.value?.status==='New'?['InProgress','Cancelled']:booking.value?.status==='InProgress'?['Closed','Cancelled']:[])
async function load(){
 loading.value=true;error.value=''
 try{
  const result=await Promise.all([getBooking(id),getEvents(),isAdmin.value?getCashiers():Promise.resolve([])])
  booking.value=result[0];events.value=result[1];cashiers.value=result[2];selected.value=booking.value.assigneeUserId??''
 }catch(e){error.value=e.message}
 finally{loading.value=false}
}
onMounted(load)
async function action(fn){
 if(busy.value)return
 busy.value=true;error.value='';notice.value=''
 try{booking.value=await fn();notice.value='Изменения сохранены.'}
 catch(e){error.value=e.message}
 finally{busy.value=false}
}
</script>
<template>
 <section>
  <router-link class="back-link" to="/">← Все бронирования</router-link>
  <div v-if="loading" class="panel state">Загрузка…</div>
  <div v-else-if="!booking" class="panel panel-pad"><p class="alert" role="alert">{{error}}</p><button class="secondary" @click="load">Повторить</button></div>
  <template v-else>
   <div class="heading"><div><p class="eyebrow">{{booking.number}} · ID {{booking.id}}</p><h1>{{booking.title}}</h1><p class="muted">{{eventName}}</p></div><span :class="['pill',booking.status]">{{names[booking.status]}}</span></div>
   <div class="detail-grid">
    <article class="panel panel-pad"><h2>Детали бронирования</h2><dl class="facts"><dt>Мероприятие</dt><dd>{{eventName}} (ID {{booking.eventId}})</dd><dt>Создатель</dt><dd>ID {{booking.createdByUserId}}</dd><dt>Кассир</dt><dd>{{cashiers.find(c=>c.id===booking.assigneeUserId)?.login || (booking.assigneeUserId?'ID '+booking.assigneeUserId:'Не назначен')}}</dd><dt>Дата создания</dt><dd>{{new Date(booking.createdAt).toLocaleString('ru-RU')}}</dd></dl><h3>Описание</h3><p class="description">{{booking.description}}</p></article>
    <aside class="panel panel-pad"><h2>Обработка</h2>
     <form v-if="isAdmin && booking.status==='New'" @submit.prevent="action(()=>assignBooking(id,selected))"><div class="field"><label for="assignee">Назначить кассира</label><select id="assignee" v-model="selected" required><option disabled value="">Выберите сотрудника</option><option v-for="c in cashiers" :key="c.id" :value="c.id">{{c.login}} (ID {{c.id}})</option></select></div><button class="primary" :disabled="busy || !selected">Назначить кассира</button><p class="hint">Назначение не меняет статус.</p></form>
     <div v-else-if="canMove && transitions.length" class="actions vertical"><button v-for="s in transitions" :key="s" :class="s==='Cancelled'?'secondary':'primary'" :disabled="busy" @click="action(()=>setBookingStatus(id,s))">{{s==='InProgress'?'Принять в работу':s==='Closed'?'Оформить билеты':'Отменить бронь'}}</button></div>
     <p v-else class="muted">На данном этапе доступен только просмотр.</p>
     <p v-if="notice" role="status" class="notice">{{notice}}</p><p v-if="error" role="alert" class="alert">{{error}}</p>
    </aside>
   </div>
  </template>
 </section>
</template>
