using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    public class ReminderService : IReminderService
    {
        private readonly AppDbContext _context;
        private readonly IEmailSender _emailSender;

        public ReminderService(AppDbContext context, IEmailSender emailSender)
        {
            _context = context;
            _emailSender = emailSender;
        }

        public async Task<int> SendOverdueRemindersAsync(Guid userId)
        {
            var overdueInstallments = await _context.Installments
                .Include(i => i.PaymentPlan)
                    .ThenInclude(p => p.Enrollment)
                        .ThenInclude(e => e.Student)
                            .ThenInclude(s => s.StudentParents)
                                .ThenInclude(sp => sp.Parent)
                .Include(i => i.PaymentPlan)
                    .ThenInclude(p => p.Enrollment)
                        .ThenInclude(e => e.Lesson)
                .Where(i => i.PaymentPlan.EkleyenKullaniciId == userId && i.PaidAmount < i.Amount && i.DueDate.Date < DateTime.Today.Date)
                .ToListAsync();

            int remindersCount = 0;

            foreach (var inst in overdueInstallments)
            {
                var enrollment = inst.PaymentPlan.Enrollment;
                var student = enrollment.Student;

                // Find financial parent
                var parent = student.StudentParents
                    .Where(sp => sp.IsFinancialResponsible)
                    .Select(sp => sp.Parent)
                    .FirstOrDefault();

                if (parent == null)
                {
                    parent = student.StudentParents
                        .Where(sp => sp.IsPrimaryContact)
                        .Select(sp => sp.Parent)
                        .FirstOrDefault();
                }

                if (parent == null)
                {
                    parent = student.StudentParents
                        .Select(sp => sp.Parent)
                        .FirstOrDefault();
                }

                if (parent == null) continue; // No parent to notify

                decimal owedAmount = inst.Amount - inst.PaidAmount;

                // Generate SMS message
                string smsMessage = $"Sayin {parent.Name}, ogrencimiz {student.Name} adina {enrollment.Lesson.Name} kursuna ait {inst.DueDate:dd.MM.yyyy} vadeli taksit odemeniz gecikmistir. Geciken Tutar: {owedAmount:C2}. Lutfen veli portalimizdan online olarak odemenizi yapiniz.";

                // Generate Email message
                string emailMessage = $@"<h3>Ödeme Hatırlatma</h3>
                    Sayın {parent.Name},<br/><br/>
                    Öğrencimiz <b>{student.Name}</b> adına <b>{enrollment.Lesson.Name}</b> kursu kaydına ait <b>{inst.DueDate:dd.MM.yyyy}</b> vadeli taksit ödemeniz gecikmiştir.<br/><br/>
                    <b>Geciken Tutar:</b> {owedAmount:C2}<br/>
                    <b>Taksit Numarası:</b> {inst.InstallmentNumber}<br/><br/>
                    Ödemenizi şubemize nakit/kart ile yapabilir veya veli portalımıza giriş yaparak online olarak güvenle ödeyebilirsiniz.<br/><br/>
                    İyi günler dileriz,<br/>
                    <b>İngiliz Kültür Dil Okulları</b>";

                // Try sending real email
                string emailStatus = "Sent";
                if (!string.IsNullOrEmpty(parent.Email))
                {
                    try
                    {
                        await _emailSender.SendEmailAsync(parent.Email, "Ödeme Hatırlatma", emailMessage);
                    }
                    catch (Exception ex)
                    {
                        emailStatus = $"Failed: {ex.Message}";
                    }
                }
                else
                {
                    emailStatus = "Failed: Email not found";
                }

                // Save Email reminder log
                var emailReminder = new PaymentReminder
                {
                    InstallmentId = inst.Id,
                    SentDate = DateTime.UtcNow,
                    Channel = ReminderChannel.Email,
                    Status = emailStatus,
                    Message = emailMessage,
                    EklemeTarihi = DateTime.UtcNow,
                    EkleyenKullaniciId = userId
                };

                // Save SMS reminder log
                var smsReminder = new PaymentReminder
                {
                    InstallmentId = inst.Id,
                    SentDate = DateTime.UtcNow,
                    Channel = ReminderChannel.SMS,
                    Status = "Sent", // Mocked as sent
                    Message = smsMessage,
                    EklemeTarihi = DateTime.UtcNow,
                    EkleyenKullaniciId = userId
                };

                _context.PaymentReminders.Add(emailReminder);
                _context.PaymentReminders.Add(smsReminder);
                
                // Mark installment status as Overdue if it's currently Pending
                if (inst.Status == InstallmentStatus.Pending || inst.Status == InstallmentStatus.PartiallyPaid)
                {
                    inst.Status = InstallmentStatus.Overdue;
                }

                remindersCount += 2;
            }

            if (remindersCount > 0)
            {
                await _context.SaveChangesAsync();
            }

            return remindersCount;
        }
    }
}
