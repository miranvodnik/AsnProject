//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule switch-statement
	//

	[DataContract]
	public class	switch_statement : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule switch-statement
		public enum production_kind : ushort	// enumerated production(s) of syntax rule switch-statement
		{
			g_switch_statement_1 = 1,	// switch '(' expression ')' switch-block

		};
		#endregion
		#region production markers associated with the syntax rule switch-statement

		// markers associated with production: switch-statement -> switch '(' expression ')' switch-block

		public enum production_marker_1 : ushort
		{
			m_expression,
			m_switch_block,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule switch-statement

		// Constructor declaration(s) associated with production(s) of syntax rule switch-statement

		//
		// Constructor associated with the following production(s)
		// switch-statement -> switch '(' expression ')' switch-block

		//

		public switch_statement (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, expression p_expression, SyntaxTreeToken p_token_2, switch_block p_switch_block) : base ((uint) ProductionID._switch_statement_ID, (uint) production_kind.g_switch_statement_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children[0] = m_switch = p_token;
			children[1] = m_lrb = p_token_1;
			children[2] = m_expression = p_expression;
			children[3] = m_rrb = p_token_2;
			children[4] = m_switch_block = p_switch_block;
		}

		public switch_statement () { }

		// Copy constructor

		public switch_statement (switch_statement p_switch_statement) : base (p_switch_statement.id, p_switch_statement.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_switch_statement.appInfo;
			switch ((production_kind) p_switch_statement.kind)
			{
				case production_kind.g_switch_statement_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
					if ((children [0] = m_switch = (p_switch_statement.m_switch != null) ? new SyntaxTreeToken (p_switch_statement.m_switch) : null) != null) m_switch.parent = this;
					if ((children [1] = m_lrb = (p_switch_statement.m_lrb != null) ? new SyntaxTreeToken (p_switch_statement.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [2] = m_expression = (p_switch_statement.m_expression != null) ? new expression (p_switch_statement.m_expression) : null) != null) m_expression.parent = this;
					if ((children [3] = m_rrb = (p_switch_statement.m_rrb != null) ? new SyntaxTreeToken (p_switch_statement.m_rrb) : null) != null) m_rrb.parent = this;
					if ((children [4] = m_switch_block = (p_switch_statement.m_switch_block != null) ? new switch_block (p_switch_statement.m_switch_block) : null) != null) m_switch_block.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "switch_statement" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new switch_statement (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_switch?.Dispose ();
			m_lrb?.Dispose ();
			m_expression?.Dispose ();
			m_rrb?.Dispose ();
			m_switch_block?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule switch-statement

		// Content changing function(s) associated with production(s) of syntax rule switch-statement

		//
		// Content changing function associated with following production(s)
		// switch-statement -> switch '(' expression ')' switch-block

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, expression p_expression, SyntaxTreeToken p_token_2, switch_block p_switch_block)
		{
			_init ();
			this.kind = (uint) production_kind.g_switch_statement_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children [0] = m_switch = p_token;
			children [1] = m_lrb = p_token_1;
			children [2] = m_expression = p_expression;
			children [3] = m_rrb = p_token_2;
			children [4] = m_switch_block = p_switch_block;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule switch-statement
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_switch != null) && m_switch.checkInclusion (element) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				(m_switch_block != null) && m_switch_block.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule switch-statement

		//
		// emit production tree node associated with any production of syntax rule switch-statement
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_switch_statement_1:
					// emit syntax tree node associated with production
					// switch-statement: switch '(' expression ')' switch-block

					s += m_switch.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_expression.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
					s += " ";
					s += m_switch_block.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule switch-statement
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "switch_statement (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_switch_statement_1:
					// emit syntax tree node associated with production
					// switch-statement: switch '(' expression ')' switch-block

					s += "switch";
					s += ' ';
					s += "lrb";
					s += ' ';
					s += m_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
					s += ' ';
					s += m_switch_block.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule switch-statement

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule switch-statement with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			switch_statement.production_kind kind = (switch_statement.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case switch_statement.production_kind.g_switch_statement_1:
					// traverse syntax tree node associated with production
					// switch-statement: switch '(' expression ')' switch-block

						m_switch.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_expression.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
						m_switch_block.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_switch?.reparent (this);
			m_lrb?.reparent (this);
			m_expression?.reparent (this);
			m_rrb?.reparent (this);
			m_switch_block?.reparent (this);
		}

		//
		// initialize object associated with syntax rule switch-statement
		//

		public void _init ()
		{
			m_switch = null;
			m_lrb = null;
			m_expression = null;
			m_rrb = null;
			m_switch_block = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule switch-statement

		// counter of all nodes associated with syntax rule switch-statement
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule switch-statement
		[DataMember (Name = "m_switch")] public SyntaxTreeToken m_switch { get; private set; }
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		[DataMember (Name = "m_switch_block")] public switch_block m_switch_block { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule switch-statement

		// delegate function (callback) prototype associated with syntax rule switch-statement
		public delegate bool switch_statement_Callback (SyntaxTreeCallbackReason reason, switch_statement.production_kind kind, switch_statement p_switch_statement);

		// event associated with syntax rule switch-statement
		public event switch_statement_Callback switch_statement_Event;

		// event trigger associated with syntax rule switch-statement
		public bool Raise_switch_statement_Event (SyntaxTreeCallbackReason reason, switch_statement.production_kind kind, switch_statement p_switch_statement)
		{
			bool? status = switch_statement_Event?.Invoke (reason, kind, p_switch_statement);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule switch-statement
		//
		// traverse syntax tree node associated with any production of syntax rule switch-statement
		//

		public void Traverse (switch_statement p_switch_statement)
		{
			if (p_switch_statement.isLocked())
				return;
			p_switch_statement.dolock();
			switch_statement.production_kind kind = (switch_statement.production_kind) p_switch_statement.kind;
			p_switch_statement.turn_reset ();
			if (Raise_switch_statement_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_switch_statement))
			switch (kind)
			{
				case switch_statement.production_kind.g_switch_statement_1:
					// traverse syntax tree node associated with production
					// switch-statement: switch '(' expression ')' switch-block

					if (Raise_switch_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_switch_statement))
						Traverse (p_switch_statement.m_expression);
					p_switch_statement.turn_inc ();
					if (Raise_switch_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_switch_statement))
						Traverse (p_switch_statement.m_switch_block);
					p_switch_statement.turn_inc ();
					Raise_switch_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_switch_statement);
				break;
			}
			Raise_switch_statement_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_switch_statement);
			p_switch_statement.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule switch-statement
		//

		public void TraverseCommon (switch_statement p_switch_statement)
		{
			switch_statement.production_kind kind = (switch_statement.production_kind) p_switch_statement.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_switch_statement))
			switch (kind)
			{
				case switch_statement.production_kind.g_switch_statement_1:
					// traverse syntax tree node associated with production
					// switch-statement: switch '(' expression ')' switch-block

						TraverseCommon (p_switch_statement.m_switch);
						TraverseCommon (p_switch_statement.m_lrb);
						TraverseCommon (p_switch_statement.m_expression);
						TraverseCommon (p_switch_statement.m_rrb);
						TraverseCommon (p_switch_statement.m_switch_block);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_switch_statement);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule switch-statement

		//
		// create syntax tree node associated with production
		// switch-statement: switch '(' expression ')' switch-block

		//

		public switch_statement switch_statement_1 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, expression p_expression, SyntaxTreeToken p_token_2, switch_block p_switch_block)
		{
			switch_statement p_switch_statement_ref = new switch_statement(p_token, p_token_1, p_expression, p_token_2, p_switch_block);
			p_token.parent = p_switch_statement_ref;
			p_token_1.parent = p_switch_statement_ref;
			p_expression.parent = p_switch_statement_ref;
			p_token_2.parent = p_switch_statement_ref;
			p_switch_block.parent = p_switch_statement_ref;
			Raise_switch_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, switch_statement.production_kind.g_switch_statement_1, p_switch_statement_ref);
			return p_switch_statement_ref;
		}
		#endregion
	};
}
