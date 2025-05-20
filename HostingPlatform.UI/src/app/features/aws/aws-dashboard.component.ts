// src/app/features/aws/aws-dashboard.component.ts
import { Component, OnInit, ViewChild } from '@angular/core';
import { MatTableDataSource } from '@angular/material/table';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { AwsService } from '../../core/aws.service';

export interface AwsInstanceRow {
  InstanceId: string;
  InstanceType: string;
  State: { Name: string };
}

@Component({
  selector: 'app-aws-dashboard',
  templateUrl: './aws-dashboard.component.html',
  styleUrls: ['./aws-dashboard.component.css']
})
export class AwsDashboardComponent implements OnInit {
  displayedColumns: string[] = ['InstanceId', 'InstanceType', 'State', 'actions'];
  dataSource = new MatTableDataSource<AwsInstanceRow>();

  @ViewChild(MatPaginator) paginator!: MatPaginator;
  @ViewChild(MatSort) sort!: MatSort;

  constructor(private awsService: AwsService) { }

  ngOnInit(): void {
    this.loadInstances();
  }

  loadInstances(): void {
    this.awsService.listInstances().subscribe((res: any) => {
     
      const rows: AwsInstanceRow[] = (res.Instances ?? []).map((i: any) => ({
        InstanceId: i.InstanceId,
        InstanceType: i.InstanceType,
        State: i.State
      }));


      this.dataSource.data = rows;
      this.dataSource.paginator = this.paginator;
      this.dataSource.sort = this.sort;
    });
  }

  stopInstance(id: string): void {
    this.awsService.stopInstance(id).subscribe(() => this.loadInstances());
  }

  terminateInstance(id: string): void {
    this.awsService.terminateInstance(id).subscribe(() => this.loadInstances());
  }
}
