<script setup>
import { USE_MOCK } from '../api/http'
defineProps({items:{type:Array,required:true},events:{type:Array,default:()=>[]}})
const labels={New:'Новая бронь',InProgress:'В обработке',Closed:'Билеты оформлены',Cancelled:'Отменена'}
</script>
<template>
 <div class="panel table-wrap"><table><thead><tr><th>Номер / ID</th><th>Название брони</th><th>Мероприятие</th><th>Статус</th><th>Кассир</th><th v-if="!USE_MOCK">Действие</th></tr></thead>
 <tbody><tr v-for="item in items" :key="item.id"><td class="number">{{item.number}}<div class="event">ID {{item.id}}</div></td><td>{{item.title}}</td><td><span>{{events.find(e=>e.id===item.eventId)?.name || 'Мероприятие'}}</span><div class="event">ID {{item.eventId}}</div></td><td><span :class="['pill',item.status]">{{labels[item.status] || item.status}}</span></td><td>{{item.assigneeUserId ? 'ID '+item.assigneeUserId : 'Не назначен'}}</td><td v-if="!USE_MOCK"><router-link class="secondary compact" :to="'/bookings/'+item.id">Открыть</router-link></td></tr></tbody></table></div>
</template>
