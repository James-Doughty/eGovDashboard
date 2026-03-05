import { Injectable, NgModule } from "@angular/core";
import { catchError, Observable, of, tap } from "rxjs";
import { Comment_WebApi } from "../WebApi/Base/Comment_WebApi";
import { CommentRequest_Model } from "../Model/Base/CommentRequest_Model";
import { Action_Result_Model } from "../Model/Base/Action_Result_Model";

@Injectable({
  providedIn: 'root',
})
@NgModule({
  providers: [Comment_WebApi]
})
export class CommentService {
  constructor(private api: Comment_WebApi) { }

  save(comment: CommentRequest_Model): Observable<Action_Result_Model> {
    return this.api.Save(comment).pipe(
      tap(data => console.log(data)),
      catchError(this.handleError<any>('saveComment'))
    );
  }

  delete(comment: CommentRequest_Model): Observable<Action_Result_Model> {
    return this.api.Delete(comment).pipe(
      tap(data => console.log(data)),
      catchError(this.handleError<any>('deleteComment'))
    );
  }

  private handleError<T>(operation = 'operation', result?: T) {
    return (error: any): Observable<T> => {
      console.error(error);
      return of(result as T);
    };
  }
}
