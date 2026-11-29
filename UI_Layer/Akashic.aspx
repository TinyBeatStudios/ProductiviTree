<%@ Page Title="Task List" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeBehind="Akashic.aspx.cs" Inherits="UI_Layer.WebForm1" %>

<asp:Content ID = "Akashic" ContentPlaceHolderID="MainContent" runat="server">

    <!-- couldn't figure out where the css files go so I'm putting them here -->

    <style>
        .book { 
            position: absolute;
            width: 80vw;
            max-width: 6000px;
            top: 10vw;
            left: 10vw;
        }
        .leftpage {
            position: relative;
            width: 28vw;
            margin-left: 10vw;
            margin-top: 5vw;
            overflow-wrap: break-word;
        }
        .rightpage {
            position: relative;
            margin-right: 10vw;
        }
        #questList {
            list-style-type: none;
            width: 30vw;
            height: 20vw;
            padding: 0;
            flex-grow: 1;
        }
        #questDetail{

        }
    </style>

    <main>
        <asp:Image ID="QuestBookImage" runat="server" ImageUrl="~/Images/Questbook.png" CssClass="book"></asp:Image>

        <!-- Contents for the quest book will go below. This includes having a set "book" background, quest information formatted properly, and maybe interactive elements like flipping pages for each quest. the left side of the book will have the quest log/list, and the right side will have the selected quest on display. -->
        
        <div class="book">

            <div class="leftpage">
                <h1>Akashic Records</h1>
                <asp:Label ID="WelcomeLabel" runat="server" Text="Welcome to the Akashic Records. Here you can view and manage your quests."></asp:Label>

                <asp:UpdatePanel ID="UpList" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:Panel ID="ListPanel" runat="server">
                            <asp:Repeater ID="questList" runat="server" OnItemCommand="questList_ItemCommand">
                                <ItemTemplate>
                                    <asp:LinkButton ID="QuestLinkButton" runat="server" CommandName="SelectQuest" CommandArgument='<%# Eval("TaskID") %>' Text='<%# Eval("Name") %>'></asp:LinkButton>
                                    <br />
                                </ItemTemplate>
                            </asp:Repeater>
                        </asp:Panel>                        
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>

            <div class="rightpage" runat="server">
                <asp:UpdatePanel ID="UpDetails" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div id="QuestDetails" runat="server">

                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </main>
</asp:Content>