import { Service } from '@angular/core';

@Service()
export class LibManage {

    books=50;

    getAvailableBooks(){
        return this.books
    }
    addBooks(quantity:number){
        if(quantity<0){
            return 'Reject count remains 50'
        }
        this.books+=quantity
        return this.books
    }
    borrowBoooks(quantity:number){
        if(quantity<=this.books){
            this.books-=quantity
            return this.books
        }
        return `Reject;Count remains ${this.books}`
        
    }
    returnBooks(quantity:number){
        return this.books+=quantity
    }
    isAvailable(quantity:number){
        if(this.books>=quantity) return true;
        return false;
    }
}
