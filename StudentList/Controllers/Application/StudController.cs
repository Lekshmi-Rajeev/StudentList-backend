using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StudentList.Controllers.Application.Dto;
using StudentList.Domain.Entity;
using StudentList.Infrastructure;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StudentList.Controllers.Application
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StudController : ControllerBase
    {
        private readonly AppDbContext DbContext;
        private readonly IMapper mapper;
        private readonly IConfiguration configuration;

        public StudController(AppDbContext DbContext,IMapper mapper,IConfiguration configuration)
        {
            this.DbContext = DbContext;
            this.mapper = mapper;
            this.configuration = configuration;
        }
        [HttpGet]
        public IActionResult GetStudents()
        {
            //var studList = DbContext.Students;
            var studDtoList = new List<studDto>();

            try
            {
                var studs = DbContext.Students.ToList();
                if (studs == null || studs.Count == 0)
                {
                    return NotFound("No Students Found");
                }
                studDtoList = mapper.Map<List<studDto>>(studs);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return Ok(studDtoList);
        }

            //foreach (var stud in studList)
            //{
            //    var dto = new studDto();
            //    dto.Id = stud.Id;
            //    dto.Name = stud.Name;
            //    dto.Department = stud.Department;
            //    dto.Marks = stud.Marks;
            //    dto.CGPA = stud.CGPA;
            //    studDtoList.Add(dto);
            //}
            //return Ok(studDtoList);
            //}


        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            var studDtoList = new studDto();
            try
            {
                var stud = DbContext.Students.FirstOrDefault(x => x.Id == id);

                //var dto=mapper.Map<studDto>(stud);


                if (stud == null)
                {
                    return NotFound("Student not found");
                }
                studDtoList = mapper.Map<studDto>(stud);
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }

                //var dto = new studDto();

                //dto.Id = stud.Id;
                //dto.Name = stud.Name;
                //dto.Department = stud.Department;
                //dto.Marks = stud.Marks;
                //dto.CGPA = stud.CGPA;

                return Ok(studDtoList);
        }


        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, studDto dto)
        {
            var stud = DbContext.Students.FirstOrDefault(x => x.Id == id);

            if (stud == null)
            {
                return NotFound("Student not found");
            }

            stud = mapper.Map<stud>(dto);
            DbContext.Students.Update(stud);

            //stud.Name = dto.Name;
            //stud.Department = dto.Department;
            //stud.Marks = dto.Marks;
            //stud.CGPA = dto.CGPA;

            DbContext.SaveChanges();

            return Ok("Student updated successfully");
        }
        [HttpPost]
        public IActionResult AddStudent([FromBody] studDto dto)
        {
            var stud = new stud();
            try
            {
                stud = mapper.Map<stud>(dto);
                DbContext.Students.Add(stud);
                DbContext.SaveChanges();

                return Ok("Student added successfully");
            }
            catch (Exception ex)
            {
                return BadRequest($"ERROR creating student:{ex.Message}");
            }
            return CreatedAtAction(nameof(GetStudents), new { id = stud.Id }, stud);
        }
            //if (dto == null)
            //{
            //    return BadRequest("Data is empty");
            //}

                //var stud = new stud
                //{
                //    Name = dto.Name,
                //    Department = dto.Department,
                //    Marks = dto.Marks,
                //    CGPA = dto.CGPA
                //};

                //DbContext.Students.Add(stud);
                //DbContext.SaveChanges();

                //return Ok("Student added successfully");
        //}
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var stud = DbContext.Students.FirstOrDefault(x => x.Id == id);

            if (stud == null)
            {
                return NotFound("Student not found");
            }

            DbContext.Students.Remove(stud);
            DbContext.SaveChanges();

            return Ok("Student deleted successfully");
        }
        [AllowAnonymous]
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequestDto dto)
        {
            var user = DbContext.Students.FirstOrDefault(u => u.Name == dto.Name && u.Department == dto.Department);
            if (user == null)
            {
                return Unauthorized();
            }

            var claims = new[]
              {
             new Claim(JwtRegisteredClaimNames.Sub, dto.Name),
             new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
      };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JwtSettings:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuration["JwtSettings:Issuer"],
                audience: configuration["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(15),
                signingCredentials: creds
                );

            string tokenKey = new JwtSecurityTokenHandler().WriteToken(token);

            var result = new LoginResponseDto
            {
                Token = tokenKey,
                Name = user.Name
            };
            return Ok(result);
        }


    }
}
