import { Pipe, PipeTransform } from '@angular/core';
@Pipe({ name: 'stars', standalone: true })
export class StarsPipe implements PipeTransform {
  transform(rating: number): string { return '★'.repeat(Math.round(rating)) + '☆'.repeat(5 - Math.round(rating)); }
}
