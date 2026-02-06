import { Component } from '@angular/core';
import { WhatsNewService } from '../../core/services/whats-new.service';
import { environment } from '../../../env/environment';
@Component({
  selector: 'app-whats-new',
  templateUrl: './whats-new.component.html',
  styleUrl: './whats-new.component.css',
})
export class WhatsNewComponent {
  showModal = false;
  version = environment.version;
  updates = [
    {
      title: '🤖 إضافة ميزات ذكية بالذكاء الاصطناعي',
      description:
        'تم دمج تقنيات الذكاء الاصطناعي لتحليل البيانات التشغيلية ومساعدة المستخدم في اتخاذ قرارات أدق وأسرع، مع توصيات ذكية مبنية على أنماط الاستخدام.',
    },
    {
      title: '📦 تطوير نظام جرد المخازن الذكي',
      description:
        'إضافة نظام جرد مخازن متقدم يتيح متابعة الأرصدة بدقة، اكتشاف الفروقات تلقائيًا، وتحليل أسباب العجز أو الزيادة باستخدام أدوات ذكية.',
    },
    {
      title: '🛡️ تعزيز نظام الصلاحيات والتحكم المتقدم',
      description:
        'تطوير نظام صلاحيات أكثر مرونة وعمقًا، يسمح بالتحكم التفصيلي في الصفحات والميزات، مع دعم الأدوار المتقدمة وسيناريوهات الوصول المختلفة.',
    },
    {
      title: '🎨 إطلاق تصميم جديد ومحسّن للواجهة',
      description:
        'تحديث شامل لتصميم الواجهة ليكون أكثر بساطة ووضوحًا، مع تحسين تجربة المستخدم، سرعة التفاعل، ودعم أفضل للأجهزة المختلفة.',
    },
  ];

  generalNotes = [
    'حل بعض الأخطاء التي كانت تؤدي إلى بطء في التقارير.',
    'تحسين تجربة المستخدم في البحث داخل الجداول.',
    'إضافة دعم للعرض الليلي (Dark Mode).',
  ];

  constructor(private whatsNewService: WhatsNewService) {}

  ngOnInit(): void {
    if (this.whatsNewService.shouldShowModal()) {
      this.showModal = true;
      setTimeout(() => {
        const modalElement = document.getElementById('whatsNewModal');
        if (modalElement) {
          modalElement.classList.add('show');
        }
      });
    }
  }

  closeModal(): void {
    this.whatsNewService.markAsSeen();
    this.showModal = false;
  }
}
