//using AutoMapper;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Domain.DTOs.Student;

namespace Infrastructure.Services
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public StudentService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // ...

        public async Task<IEnumerable<StudentDto>> GetStudentsAsync(Guid userId)
        {
            var students = await _context.Students
                .Include(x => x.Branch)
                .Include(x => x.Classroom)
                .Include(x => x.StudentParents)
                    .ThenInclude(sp => sp.Parent)
                .Where(x => x.EkleyenKullaniciId == userId || x.EkleyenKullaniciId == null)
                .ToListAsync();

            return _mapper.Map<IEnumerable<StudentDto>>(students);
        }

        public async Task<StudentDto> GetStudentByIdAsync(Guid id)
        {
            var student = await _context.Students
                .Include(x => x.Branch)
                .Include(x => x.Classroom)
                .Include(x => x.StudentParents)
                    .ThenInclude(sp => sp.Parent)
                .FirstOrDefaultAsync(x => x.Id == id);
            return _mapper.Map<StudentDto>(student);
        }

        public async Task<StudentDto> CreateStudentAsync(CreateStudentDto createStudentDto)
        {
            var student = _mapper.Map<Student>(createStudentDto);
            student.EklemeTarihi = DateTime.UtcNow;
            student.EkleyenKullaniciId = createStudentDto.EkleyenKullaniciId;
            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            if (createStudentDto.ParentId.HasValue)
            {
                var studentParent = new StudentParent
                {
                    StudentId = student.Id,
                    ParentId = createStudentDto.ParentId.Value,
                    RelationshipType = Domain.Enums.RelationshipType.Other,
                    EklemeTarihi = DateTime.UtcNow,
                    EkleyenKullaniciId = createStudentDto.EkleyenKullaniciId
                };
                _context.StudentParents.Add(studentParent);
                await _context.SaveChangesAsync();
            }

            return await GetStudentByIdAsync(student.Id);
        }

        public async Task<StudentDto> UpdateStudentAsync(UpdateStudentDto updateStudentDto)
        {
            var student = await _context.Students
                .Include(s => s.StudentParents)
                .FirstOrDefaultAsync(s => s.Id == updateStudentDto.Id);
            if (student == null)
            {
                return null;
            }

            _mapper.Map(updateStudentDto, student);
            _context.Students.Update(student);

            // Handle parent linkage
            if (updateStudentDto.ParentId.HasValue)
            {
                var existingLinks = student.StudentParents.ToList();
                var isAlreadyLinked = existingLinks.Any(el => el.ParentId == updateStudentDto.ParentId.Value);
                if (!isAlreadyLinked)
                {
                    // Remove old links
                    _context.StudentParents.RemoveRange(existingLinks);

                    // Add new link
                    var studentParent = new StudentParent
                    {
                        StudentId = student.Id,
                        ParentId = updateStudentDto.ParentId.Value,
                        RelationshipType = Domain.Enums.RelationshipType.Other,
                        EklemeTarihi = DateTime.UtcNow,
                        EkleyenKullaniciId = updateStudentDto.GuncelleyenKullaniciId
                    };
                    _context.StudentParents.Add(studentParent);
                }
            }
            else
            {
                // Remove all links if parent is nullified
                var existingLinks = student.StudentParents.ToList();
                _context.StudentParents.RemoveRange(existingLinks);
            }

            await _context.SaveChangesAsync();
            return await GetStudentByIdAsync(student.Id);
        }

        public async Task<int> DeleteStudentAsync(Guid id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return -1;
            }

            _context.Students.Remove(student);
            return await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsByTcAsync(string tcKimlikNo, Guid? excludeId = null)
        {
            if (string.IsNullOrEmpty(tcKimlikNo)) return false;
            
            if (excludeId.HasValue)
            {
                return await _context.Students.AnyAsync(s => s.TcKimlikNo == tcKimlikNo && s.Id != excludeId.Value);
            }
            return await _context.Students.AnyAsync(s => s.TcKimlikNo == tcKimlikNo);
        }
    }
}
