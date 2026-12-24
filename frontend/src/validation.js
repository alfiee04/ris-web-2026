export function validateBooking(form) {
 const title=form.title.trim(),description=form.description.trim(),eventId=form.eventId
 const errors={}
 if(title.length<5||title.length>80) errors.title='Название: от 5 до 80 символов.'
 if(!Number.isInteger(eventId)||eventId<=0) errors.eventId='Укажите положительный целый ID мероприятия.'
 if(description.length<10||description.length>500) errors.description='Описание: от 10 до 500 символов.'
 return {errors,body:{title,eventId,description}}
}
