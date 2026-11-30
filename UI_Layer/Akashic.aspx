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
            display: flex;
            padding: 5vw;
        }
        .leftpage {
            position: relative;
            width: 28vw;
            height: 35vw;
            margin-left: 8.5vw;
            margin-top: 5vw;
            overflow-wrap: break-word;
        }
        .rightpage {
            position: relative;
            margin-top: 5vw;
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
            text-align: center;
        }

        .backbutton {
            max-width: 100px;
            max-height: 100px;
            height: auto;
        }
        .buttondiv{
            position: absolute;
            bottom: 7vw;
        }
        
        .task-page,
        .task-page * {
            color: saddlebrown;
        }

        .buttons {
            border: none;
            background-color: transparent;
            cursor: pointer;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        }

        main.task-page input.buttons,
        main.task-page input.buttons:hover,
        main.task-page input.buttons:focus,
        main.task-page input.buttons:active {
            color: saddlebrown;
            background-color: transparent;
            border-color: transparent;
        }

        .editBox {
            width: 15vw;
            max-width: 200px;
            resize: none;
            font-size: 10px;
        }
    </style>

    <main class="task-page">
        <asp:Image ID="QuestBookImage" runat="server" ImageUrl="~/Images/questbook.png" CssClass="book"></asp:Image>

        <!-- Contents for the quest book will go below. This includes having a set "book" background, quest information formatted properly, and maybe interactive elements like flipping pages for each quest. the left side of the book will have the quest log/list, and the right side will have the selected quest on display. -->
        
        <div class="book">

            <div class="leftpage">
                <h1>Akashic Records</h1>
                <asp:Label ID="WelcomeLabel" runat="server" Text="Welcome to the Akashic Records. Here you can view and manage your most recent quests."></asp:Label>

                <asp:UpdatePanel ID="UpList" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:Panel ID="ListPanel" runat="server">
                            <asp:Repeater ID="questList" runat="server" OnItemCommand="QuestList_ItemCommand">
                                <ItemTemplate>
                                    <asp:LinkButton ID="QuestLinkButton" runat="server" CommandName="SelectQuest" CommandArgument='<%# Eval("TaskID") %>' Text='<%# Eval("Name") %>'></asp:LinkButton>
                                    <br />
                                </ItemTemplate>
                            </asp:Repeater>
                        </asp:Panel>
                    </ContentTemplate>
                </asp:UpdatePanel>


                <div class="buttondiv">
                    <asp:Image runat="server" ImageUrl="~/Images/paperpatch.png" CssClass="backbutton"/>
                    <asp:Image runat="server" ImageUrl="~/Images/paperpatch.png" CssClass="backbutton"/>
                    <asp:Image runat="server" ImageUrl="~/Images/paperpatch.png" CssClass="backbutton"/>
                </div>
                <div class="buttondiv">
                    <asp:Button ID="newQuest" runat="server" Text="Create Quest" OnClick="NewQuest_Click" CssClass="buttons"/>
                    <asp:Button ID="view" runat="server" Text="Edit Quest" OnClick="Switch_Click" CssClass="buttons"/>
                    <asp:Button ID="update" runat="server" Text="Save Quest" OnClick="Save_Click" CssClass="buttons"/>
                </div>
            </div>

            <div class="rightpage" runat="server">
                <asp:UpdatePanel ID="UpDetails" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div id="QuestDetails" runat="server">
                            <h1>Quest Title :
                                <asp:Label ID="QuestTitle" runat="server" Text="" ></asp:Label>
                                <asp:TextBox ID="editTitle" runat="server" Text="" Visible="false" CssClass="editBox" placeholder="Enter quest name"></asp:TextBox>
                            </h1>

                            <p>Quest Description: 
                                <asp:Label ID="Description" runat="server" Text=""></asp:Label>
                                <asp:TextBox ID="editDescription" runat="server" Text="" Visible="false" CssClass="editBox" placeholder="Enter quest description"></asp:TextBox>
                            </p>
                            
                            <h3>Duration: 
                                <asp:Label ID="Duration" runat="server" Text="" ></asp:Label>
                                <asp:TextBox ID="editDuration" runat="server" Text="" Visible="false" CssClass="editBox" placeholder="Enter duration (minutes)"></asp:TextBox>
                            </h3>

                            <h4>Short Breaks: 
                                <asp:Label ID="Short" runat="server" Text="" ></asp:Label>
                                <asp:TextBox ID="editShort" runat="server" Text="" Visible="false" CssClass="editBox" placeholder="Enter short break duration (minutes)"></asp:TextBox>
                            </h4>

                            <h4>
                                Long Breaks:
                                <asp:Label ID="Long" runat="server" Text="" ></asp:Label>
                                <asp:TextBox ID="editLong" runat="server" Text="" Visible="false" CssClass="editBox" placeholder="Enter long break duration (minutes)"></asp:TextBox>
                            </h4>

                            <h4>Reward: 
                                <asp:Label ID="Reward" runat="server" Text="" ></asp:Label>
                                <asp:TextBox ID="editReward" runat="server" Text="" Visible="false" CssClass="editBox" placeholder="Enter reward type"></asp:TextBox>
                            </h4>

                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
                
                <asp:Label ID="message" runat="server" Text="Error Message" Visible="false" style="color: red;"></asp:Label>

            </div>
        </div>
    </main>
</asp:Content>