// src/app/features/aws/aws.component.ts
import { Component, OnInit, ViewChild, AfterViewInit } from '@angular/core';
import { MatTableDataSource } from '@angular/material/table';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { AwsService } from '../../core/aws.service';
import { AwsInstance } from '../../models/instance.model';


@Component({
  selector: 'app-aws',
  templateUrl: './aws.component.html',
  styleUrls: ['./aws.component.css']
})
export class AwsComponent implements OnInit, AfterViewInit {
  awsColumns: string[] = ['name', 'tipo', 'status', 'acciones'];
  dataSource = new MatTableDataSource<AwsInstance>([]);
  @ViewChild(MatPaginator) paginator!: MatPaginator;
  @ViewChild(MatSort) sort!: MatSort;

  constructor(private awsService: AwsService) { }

  ngOnInit(): void {
    this.loadInstances();
  }

  ngAfterViewInit() {
    this.dataSource.paginator = this.paginator;
    this.dataSource.sort = this.sort;
  }

  private loadInstances() {
    this.awsService.listInstances().subscribe(res => {
      this.dataSource.data = res.Instances || [];
    }, _ => alert('Error al cargar instancias AWS'));
  }

  createInstance() {
    this.awsService.launchInstance().subscribe(_ => {
      this.loadInstances();
    }, _ => alert('Error al crear instancia'));
  }
  /*
  startInstance(inst: AwsInstance) {
    this.awsService.startInstance(inst.InstanceId!).subscribe(_ => {
      this.loadInstances();
    }, _ => alert('Error al iniciar instancia'));
  }
  */

  stopInstance(inst: AwsInstance) {
    this.awsService.stopInstance(inst.InstanceId!).subscribe(_ => {
      this.loadInstances();
    }, _ => alert('Error al detener instancia'));
  }
}
