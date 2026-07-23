<%@ Page Title="Home" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="MealoraFastFoods.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        /* Break out of container for full width hero */
        .hero-section {
            background: linear-gradient(rgba(0,0,0,0.6), rgba(0,0,0,0.6)), url('<%= ResolveUrl("~/images/hero-bg.jpg") %>') no-repeat center center;
            background-size: cover;
            min-height: 90vh;
            display: flex;
            align-items: center;
            position: relative;
            overflow: hidden;
            width: 100vw;
            left: 50%;
            margin-left: -50vw;
            margin-right: -50vw;
            padding: 60px 40px;
            box-sizing: border-box;
        }

        .hero-inner {
            width: 100%;
            max-width: 1200px;
            margin: 0 auto;
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 40px;
        }

        .hero-text {
            flex: 1;
        }

            .hero-text h1 {
                font-family: 'Georgia', serif;
                font-size: 3.5rem;
                font-weight: 700;
                color: #ffffff;
                line-height: 1.2;
                margin-bottom: 20px;
            }

            .hero-text p {
                color: #cccccc;
                font-size: 1.1rem;
                line-height: 1.7;
                margin-bottom: 30px;
                max-width: 500px;
            }

        .hero-btn {
            background-color: #F4B223;
            color: #000000;
            padding: 14px 35px;
            border-radius: 30px;
            text-decoration: none;
            font-size: 1rem;
            font-weight: 600;
            display: inline-block;
            transition: background 0.3s ease;
        }

            .hero-btn:hover {
                background-color: #e0a01c;
                color: #000;
                text-decoration: none;
            }

        .hero-dots {
            position: absolute;
            bottom: 30px;
            left: 50%;
            transform: translateX(-50%);
            display: flex;
            gap: 8px;
        }

            .hero-dots span {
                width: 12px;
                height: 12px;
                border-radius: 50%;
                background: #555;
                display: inline-block;
            }

                .hero-dots span.active {
                    background: #F4B223;
                }

        .offer_section {
            padding: 60px 0;
        }

            .offer_section .box img {
                width: 100%;
                height: 250px;
                object-fit: cover;
                border-radius: 1rem 1rem 0 0;
            }

        .food_section {
            padding: 60px 0;
        }

        .heading_center {
            text-align: center;
            margin-bottom: 40px;
        }

            .heading_center h2 {
                font-size: 2rem;
                font-weight: 700;
            }

        @media (max-width: 768px) {
            .hero-inner {
                flex-direction: column;
                text-align: center;
            }

            .hero-text h1 {
                font-size: 2.2rem;
            }

            .hero-image img {
                max-width: 300px;
                height: 280px;
            }
        }
    </style>

    <!-- HERO SECTION - full width dark background -->
    <div class="hero-section">
        <div class="hero-inner">
            <div class="hero-text">
                <h1>Fast Food Restaurant</h1>
                <p>Order your favorite meals online from Mealora – fast, tasty, and delivered straight to your door across Uganda.</p>
                <a href='<%= ResolveUrl("~/Menu.aspx") %>' class="hero-btn">Order Now</a>
            </div>
        </div>
        <div class="hero-dots">
            <span class="active"></span>
            <span></span>
            <span></span>
        </div>
    </div>

    <!-- OFFERS SECTION -->
    <section class="offer_section">
        <div class="container">
            <div class="row">
                <div class="col-md-6">
                    <div class="box">
                        <div class="img-box">
                            <img src='<%= ResolveUrl("~/images/o1.jpg") %>' alt="Offer" class="img-fluid">
                        </div>
                        <div class="detail-box p-3">
                            <h5>Tasty Thursdays</h5>
                            <h6><span>20%</span> Off</h6>
                            <a href='<%= ResolveUrl("~/Menu.aspx") %>' class="btn-gold btn">Order Now</a>
                        </div>
                    </div>
                </div>
                <div class="col-md-6">
                    <div class="box">
                        <div class="img-box">
                            <img src='<%= ResolveUrl("~/images/o2.jpg") %>' alt="Offer" class="img-fluid">
                        </div>
                        <div class="detail-box p-3">
                            <h5>Pizza Days</h5>
                            <h6><span>15%</span> Off</h6>
                            <a href='<%= ResolveUrl("~/Menu.aspx") %>' class="btn-gold btn">Order Now</a>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </section>

    <!-- MENU SECTION -->
    <section class="food_section">
        <div class="container">
            <div class="heading_container heading_center">
                <h2>Our Menu</h2>
            </div>
            <div class="row">
                <asp:Repeater ID="FeaturedItemsRepeater" runat="server">
                    <ItemTemplate>
                        <div class="col-sm-6 col-lg-4 mb-4">
                            <div class="box">
                                <div class="img-box">
                                    <img src='<%# Eval("ImageURL") %>' alt='<%# Eval("ItemName") %>'
                                        style="width: 100%; height: 180px; object-fit: cover; border-radius: 1rem 1rem 0 0;">
                                </div>
                                <div class="detail-box p-3">
                                    <h5><%# Eval("ItemName") %></h5>
                                    <p><%# Eval("Description") %></p>
                                    <div class="options d-flex justify-content-between align-items-center">
                                        <h6 class="total-price">UGX <%# Eval("Price", "{0:N0}") %></h6>
                                        <a href='<%= ResolveUrl("~/Menu.aspx") %>' class="btn-gold btn-sm btn">
                                            <i class="fa fa-shopping-cart"></i>
                                        </a>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <div class="text-center mt-4">
                <a href='<%= ResolveUrl("~/Menu.aspx") %>' class="btn-gold btn">View More</a>
            </div>
        </div>
    </section>

</asp:Content>
