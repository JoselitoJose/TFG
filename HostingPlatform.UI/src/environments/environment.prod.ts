// src/environments/environment.prod.ts
export const environment = {
  production: true,
  apiUrl: 'https://api.hostingtfg.me/api',   // la URL pública de tu API .NET
  cognitoDomain: 'https://eu-north-1gdfzbh0eq.auth.eu-north-1.amazoncognito.com',
  domain: 'hostingtfg.me', 
  // …mismas keys que en environment.ts
  cognito: {
    domain: 'https://auth.hostingtfg.me',
    clientId: '1lt5uekni8074t34rgq95pmrl6'
  }
};
