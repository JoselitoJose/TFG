import { Component, OnInit } from '@angular/core';
import { AwsService } from '../../core/aws.service';

@Component({
  selector: 'app-instance-management',
  templateUrl: './instance-management.component.html',
  styleUrls: ['./instance-management.component.scss']
})
export class InstanceManagementComponent implements OnInit {
  instances: any[] = [];
  displayedColumns = ['InstanceId', 'State', 'actions'];

  constructor(private awsService: AwsService) { }

  ngOnInit() {
    this.loadInstances();
  }

  loadInstances() {
    this.awsService.listInstances().subscribe((res: any) => this.instances = res.Instances || []);
  }

  startInstance(id: string) {
    this.awsService.launchInstance().subscribe(() => this.loadInstances());
  }

  stopInstance(id: string) {
    this.awsService.stopInstance(id).subscribe(() => this.loadInstances());
  }

  terminateInstance(id: string) {
    this.awsService.terminateInstance(id).subscribe(() => this.loadInstances());
  }
}
