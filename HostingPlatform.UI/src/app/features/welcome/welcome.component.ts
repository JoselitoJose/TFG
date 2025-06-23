import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { ViewportScroller } from '@angular/common';
import { AuthService } from '../../core/auth.service';

interface Feature {
  icon: string;
  title: string;
  description: string;
}
interface Stat { value: string; label: string; }
interface Benefit { image: string; title: string; text: string; }
interface Plan { name: string; price: string; features: string[]; highlight?: boolean; }
interface Faq { question: string; answer: string; open: boolean; }

@Component({
  selector: 'app-welcome',
  templateUrl: './welcome.component.html',
  styleUrls: ['./welcome.component.css']
})
export class WelcomeComponent implements OnInit {
  year = new Date().getFullYear();
  menuOpen = false;

  /* ---------- CONTENIDO DINÁMICO ---------- */
  features: Feature[] = [
    { icon: 'auto_graph', title: 'Escalado automático', description: 'Añade recursos en tiempo real sin tiempos de inactividad.' },
    { icon: 'security', title: 'TLS 1.3 + WAF', description: 'Seguridad perimetral y cifrado extremo a extremo.' },
    { icon: 'speed', title: 'CDN global', description: 'Latencia < 40 ms en 200+ nodos distribuidos.' },
    { icon: 'support', title: 'Soporte 24/7', description: 'Chat, mail y comunidad con respuesta media de 5 min.' }
  ];

  stats: Stat[] = [
    { value: '99.99 %', label: 'Disponibilidad SLA' },
    { value: '200+ PoP', label: 'Ubicaciones CDN' },
    { value: '< 1 ms', label: 'Time-to-First-Byte' }
  ];

  benefits: Benefit[] = [
    { image: 'assets/img/benefit1.png', title: 'Deploy sin fricción', text: 'Conecta tu repo y publica con CI/CD en menos de 60 s.' },
    { image: 'assets/img/benefit2.png', title: 'Panel intuitivo', text: 'Gestiona dominios, SSL y métricas desde un solo lugar.' },
    { image: 'assets/img/benefit3.png', title: 'Facturación clara', text: 'Paga solo lo que usas. Sin costes ocultos.' }
  ];

  plans: Plan[] = [
    {
      name: 'FREE (Académico)',
      price: '0 €',
      features: ['1 sitio estático', '1 GB de almacenamiento', 'SSL incluido', 'Subdominio *.hostingtfg.me'],
      highlight: true
    },
    {
      name: 'PRO',
      price: 'Proximamente..',
      features: ['Sitios ilimitados', '25 GB de almacenamiento', 'CDN global', 'Backups diarios']
    },
    {
      name: 'ENTERPRISE',
      price: 'Proximamente...',
      features: ['Escalado dedicado', 'Soporte premium', 'Red privada virtual', 'SLA contractual']
    }
  ];

  faqs: Faq[] = [
    { question: '¿Qué significa que sea un proyecto académico?', answer: 'La plataforma se ha desarrollado como Trabajo Fin de Grado. Puede contener funcionalidades en beta y no está pensada para producción crítica.', open: false },
    { question: '¿Cómo creo mi cuenta gratuita?', answer: 'Pulsa “Comenzar” o en "Acceder", regístrate con tu correo universitario y tendrás acceso inmediato.', open: false },
    { question: '¿Puedo migrar después a PRO?', answer: 'Sí. Podrás actualizar tu plan desde el panel sin perder tus datos.', open: false },
    { question: '¿Dónde se almacenan mis datos?', answer: 'En data-centers europeos con redundancia geográfica.', open: false }
  ];
  /* ---------------------------------------- */

  constructor(
    private auth: AuthService,
    private router: Router,
    private scroller: ViewportScroller
  ) { }

  ngOnInit(): void {
    this.auth.isAuthenticated().subscribe(ok => {
      if (ok) this.router.navigateByUrl('/dashboard');
    });
  }

  /* ---------- UTILIDADES UI ---------- */
  goToAuth(): void { this.auth.login(); }

  scrollTo(id: string): void {
    document.getElementById(id)?.scrollIntoView({ behavior: 'smooth' });
  }

  toggleMenu(): void {
    this.menuOpen = !this.menuOpen;
    document.querySelector('.nav-links')?.classList.toggle('open', this.menuOpen);
  }

  toggleFaq(f: Faq): void { f.open = !f.open; }
}
