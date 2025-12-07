using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TranVanTung_231230954.Models.Entity;

public partial class HangHoa
{
    public int MaHang { get; set; }
    [Required(ErrorMessage ="Mã loại không được bỏ trống")]
    public int MaLoai { get; set; }
    [Required(ErrorMessage = "Tên hàng không được để trông")]
    public string TenHang { get; set; } = null!;
    [Required(ErrorMessage = "Giá không được để trống")]
    [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "Giá phải là số và có thể có tối đa 2 chữ số sau dấu thập phân")]
    public decimal Gia { get; set; }
    [Required(ErrorMessage ="Ảnh không được để trống")]
    [RegularExpression(@"^.*\.(jpg|jpeg|png|gif)$", ErrorMessage = "Ảnh phải có đuôi jpg, jpeg, png hoặc gif")]
    public string? Anh { get; set; }

    [ValidateNever]
    public virtual LoaiHang MaLoaiNavigation { get; set; } = null!;
}
