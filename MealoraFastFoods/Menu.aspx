<%@ Page Title="Menu" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Menu.aspx.cs" Inherits="MealoraFastFoods.Menu" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container my-4">
        <div class="heading_container heading_center"><h2>Our Full Menu</h2></div>
        <ul class="filters_menu list-inline text-center" id="categoryFilter">
            <li class="active list-inline-item" data-filter="*"><a href="Menu.aspx">All</a></li>
            <asp:Repeater ID="CategoriesRepeater" runat="server" OnItemDataBound="CategoriesRepeater_ItemDataBound">
                <ItemTemplate>
                    <li runat="server" id="CategoryLi" class="list-inline-item"><a href='Menu.aspx?category=<%# Eval("CategoryID") %>' class="category-link"><%# Eval("CategoryName") %></a></li>
                </ItemTemplate>
            </asp:Repeater>
        </ul>
        <div class="row grid">
            <asp:Repeater ID="MenuItemsRepeater" runat="server" OnItemDataBound="MenuItemsRepeater_ItemDataBound">
                <ItemTemplate>
                    <div runat="server" id="ItemDiv" class='col-sm-6 col-lg-4 all mb-4'>
                        <div class="box">
                            <div class="img-box"><img src='<%# Eval("ImageURL") %>' alt='<%# Eval("ItemName") %>' style="width:100%; height:180px; object-fit:cover; border-radius:1rem 1rem 0 0;"></div>
                            <div class="detail-box p-3">
                                <h5><%# Eval("ItemName") %></h5>
                                <p><%# Eval("Description") %></p>
                                <div class="options d-flex justify-content-between align-items-center">
                                    <h6 class="total-price">UGX <%# Eval("Price", "{0:N0}") %></h6>
                                    <div class="input-group" style="width: 110px;">
                                        <asp:TextBox ID="QuantityBox" runat="server" Text="1" CssClass="form-control text-center" style="width:50px; margin-right:5px;" />
                                        <asp:LinkButton ID="AddToCartBtn" runat="server" CommandArgument='<%# Eval("ItemID") %>' OnClick="AddToCart_Click" CssClass="btn-gold btn-sm" ToolTip="Add to Cart">
                                            <i class="fa fa-shopping-cart"></i>
                                        </asp:LinkButton>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
    <style>
        /* Category link hover/active styles */
        .filters_menu .list-inline-item a {
            color: #333;
            padding: .4rem .9rem;
            display: inline-block;
            border-radius: .25rem;
            transition: background .15s, color .15s;
        }
        .filters_menu .list-inline-item a:hover {
            background: #d69e2e;
            color: #fff;
            text-decoration: none;
        }
        .filters_menu .list-inline-item.active a {
            background: #c27712;
            color: #fff;
        }
    </style>
    <script src="https://unpkg.com/isotope-layout@3.0.4/dist/isotope.pkgd.min.js"></script>
    <script src="Scripts/MenuFilter.js"></script>
</asp:Content>