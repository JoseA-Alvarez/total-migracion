import { Component } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { catchError, Observable, of } from 'rxjs';
import { MatSnackBar } from '@angular/material/snack-bar';
import { environment } from '@souto-manager-ui/shared-components';

@Component({
  selector: 'souto-manager-ui-main-total-logistic',
  templateUrl: './main-total-logistic.component.html',
  styleUrls: ['./main-total-logistic.component.scss']
})
export class MainTotalLogisticComponent {
  file: any;
  fileAes: any;
  private formData: FormData = new FormData();
  private formDataAes: FormData = new FormData();

  constructor(private http: HttpClient, private snackBar: MatSnackBar) {}

  convert() {
    const totalLogisticUrl = `${environment.apiUrl}/total-logistic/convert-csv`;

    this.http.post(
      totalLogisticUrl,
      this.formData,
      {
        responseType: 'blob',
      }
    ).pipe(catchError(error => {
      const err = 'Error en la conversion del csv';
      console.log(err, error);
      this.snackBar.open(err, 'Error', { duration: 3000 });
      return of(err);
    })).subscribe((res: any) => {

      const downloadURL = window.URL.createObjectURL(res);
      const link = document.createElement('a');
      link.href = downloadURL;
      link.download = `Convert - ${this.file.name}`;
      link.click();
    });
  }

  convertIpsi() {
    const totalLogisticUrl = `${environment.apiUrl}/total-logistic/convert-csv-ipsi`;

    this.http.post(
      totalLogisticUrl,
      this.formData,
      {
        responseType: 'blob',
      }
    ).pipe(catchError(error => {
      const err = 'Error en la generacion del csv';
      console.log(err, error);
      this.snackBar.open(err, 'Error', { duration: 3000 });
      return of(err);
    })).subscribe((res: any) => {

      const downloadURL = window.URL.createObjectURL(res);
      const link = document.createElement('a');
      link.href = downloadURL;
      link.download = `IPSI - ${this.file.name}`;
      link.click();
    });
  }

  onFileSelect($event: Event) {
    // @ts-ignore
    const fileData = $event.target['files'];

    this.file = fileData[0];
    const blob = this.file as Blob;

    this.formData = new FormData();
    this.formData.append('file', blob as File, this.file.name);


  }

  convertAes() {
    const totalLogisticUrl = `${environment.apiUrl}/total-logistic/convert-aes-csv`;

    this.http.post(
      totalLogisticUrl,
      this.formDataAes,
      {
        responseType: 'blob',
      }
    ).pipe(catchError(error => {
      const err = 'Error en la conversion del csv';
      console.log(err, error);
      this.snackBar.open(err, 'Error', { duration: 3000 });
      return of(err);
    })).subscribe((res: any) => {

      const downloadURL = window.URL.createObjectURL(res);
      const link = document.createElement('a');
      link.href = downloadURL;
      link.download = `Convert - ${this.fileAes.name}-c.zip`;
      link.click();
    });
  }

  onFileAesSelect($event: Event) {
    const fileData = $event.target['files'];

    this.fileAes = fileData[0];
    const blob = this.fileAes as Blob;

    this.formDataAes = new FormData();
    this.formDataAes.append('file', blob as File, this.fileAes.name);
  }
}
