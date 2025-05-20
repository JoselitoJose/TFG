// src/app/features/aws/aws-launch.component.ts
import { Component } from '@angular/core';
import { AwsService } from '../../core/aws.service';

@Component({
  selector: 'app-aws-launch',
  templateUrl: './aws-launch.component.html',
  styleUrls: ['./aws-launch.component.css']
})
export class AwsLaunchComponent {
  launching = false;
  constructor(private aws: AwsService) { }

  launchInstance() {
    this.launching = true;
    this.aws.launchInstance()
      .subscribe(() => this.launching = false, () => this.launching = false);
  }
}
