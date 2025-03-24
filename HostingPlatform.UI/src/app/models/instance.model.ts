export interface AwsInstance {
  InstanceId: string;
  State: any; // Por ejemplo, { Name: string } (ajusta según la respuesta de la API)
  InstanceType: string;
  // Agrega otros campos necesarios
}
