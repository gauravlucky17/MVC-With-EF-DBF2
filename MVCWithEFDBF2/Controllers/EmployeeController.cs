using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using MVCWithEFDBF2.Models;

namespace MVCWithEFDBF2.Controllers
{
    public class EmployeeController : Controller
    {
        MNCDBEntities dc = new MNCDBEntities();
        public ViewResult DisplayEmployees()
        {
            var Emps = dc.Employees.Where(E => E.Status == true);
            return View(Emps);
        }
        public ViewResult DisplayEmployee(int Eid)
        {
            var Emps = dc.Employees.Find(Eid); // where and find methods help us to get the value so we dont write dal class
            // where return table and find return single record

            //var Emp = dc.Employees.Where(E => E.Eid == Eid).Include(E => E.Department).Single();
            //this is  eager loading upper code is lazy loding that is also default 
            return View(Emps);
        }

        [HttpGet]
        public ViewResult AddEmployee()
        {
            ViewBag.Did = new SelectList(dc.Departments, "Did", "Dname"); // simply selectlist will minimize the code 
            return View();
        }
        [HttpPost]
        public ActionResult AddEmployee(Employee emp)//creating an instance of employee table    Employee emp
        {
            try
            {

                emp.Status = true;
                dc.Employees.Add(emp);
                dc.SaveChanges();
                return RedirectToAction("DisplayEmployees");

            }
            catch (Exception )
            {
                return View(emp);
            }
        }


        public ViewResult EditEmployee(int Eid)
        {
            var emp = dc.Employees.Find(Eid);
            ViewBag.Did = new SelectList(dc.Departments, "Did", "Dname",emp.Did);
            return View(emp);
        }

        public ActionResult UpdateEmployee(Employee emp)
        {
            try
            {
                emp.Status = true;
                dc.Entry(emp).State = EntityState.Modified;
                dc.SaveChanges();
                return RedirectToAction("DisplayEmployees");
            }
            catch(Exception)
            {
                return View("EditEmployee", emp);
            }
        }
        [HttpGet]
        public ViewResult DeleteEmployee(int Eid)
        {
            Employee Emp = dc.Employees.Find(Eid);
            return View(Emp);
        }

        [HttpPost]
        public ActionResult DeleteEmployee(Employee emp)
        {
            try
            {
                dc.Entry(emp).State = EntityState.Modified;
                dc.SaveChanges();
                // dc.Employees.Remove(emp); // permanent deltetion
                //If we want to delete the record permanently comment the above statement and un-comment the below: 
                //dc.Entry(Emp).State = EntityState.Deleted;  
                return RedirectToAction("DisplayEmployees");
            }
            catch (Exception)
            {
                return View("EditEmployee", emp);
            }

        }
    }
}