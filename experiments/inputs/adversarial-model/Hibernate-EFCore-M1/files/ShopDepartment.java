package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopDepartments", schema = "{{schema}}")
public class ShopDepartment {
    @Id
    @Column(name = "DepartmentId")
    private Integer DepartmentId;

    @Column(name = "ParentDepartmentId", insertable = false, updatable = false)
    private Integer ParentDepartmentId;

    @ManyToOne
    @JoinColumn(name = "ParentDepartmentId")
    private ShopDepartment parent;

    @Column(name = "Name", nullable = false)
    private String Name;
}
