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
	// class associated with syntax rule foreach-statement
	//

	[DataContract]
	public class	foreach_statement : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule foreach-statement
		public enum production_kind : ushort	// enumerated production(s) of syntax rule foreach-statement
		{
			g_foreach_statement_1 = 1,	// foreach '(' ref-readonly-optional local-variable-type identifier-optional in expression ')' embedded-statement

		};
		#endregion
		#region production markers associated with the syntax rule foreach-statement

		// markers associated with production: foreach-statement -> foreach '(' ref-readonly-optional local-variable-type identifier-optional in expression ')' embedded-statement

		public enum production_marker_1 : ushort
		{
			m_ref_readonly_optional,
			m_local_variable_type,
			m_identifier_optional,
			m_expression,
			m_embedded_statement,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule foreach-statement

		// Constructor declaration(s) associated with production(s) of syntax rule foreach-statement

		//
		// Constructor associated with the following production(s)
		// foreach-statement -> foreach '(' ref-readonly-optional local-variable-type identifier-optional in expression ')' embedded-statement

		//

		public foreach_statement (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, ref_readonly_optional p_ref_readonly_optional, local_variable_type p_local_variable_type, identifier_optional p_identifier_optional, SyntaxTreeToken p_token_2, expression p_expression, SyntaxTreeToken p_token_3, embedded_statement p_embedded_statement) : base ((uint) ProductionID._foreach_statement_ID, (uint) production_kind.g_foreach_statement_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 9);
			children[0] = m_foreach = p_token;
			children[1] = m_lrb = p_token_1;
			children[2] = m_ref_readonly_optional = p_ref_readonly_optional;
			children[3] = m_local_variable_type = p_local_variable_type;
			children[4] = m_identifier_optional = p_identifier_optional;
			children[5] = m_in = p_token_2;
			children[6] = m_expression = p_expression;
			children[7] = m_rrb = p_token_3;
			children[8] = m_embedded_statement = p_embedded_statement;
		}

		public foreach_statement () { }

		// Copy constructor

		public foreach_statement (foreach_statement p_foreach_statement) : base (p_foreach_statement.id, p_foreach_statement.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_foreach_statement.appInfo;
			switch ((production_kind) p_foreach_statement.kind)
			{
				case production_kind.g_foreach_statement_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 9);
					if ((children [0] = m_foreach = (p_foreach_statement.m_foreach != null) ? new SyntaxTreeToken (p_foreach_statement.m_foreach) : null) != null) m_foreach.parent = this;
					if ((children [1] = m_lrb = (p_foreach_statement.m_lrb != null) ? new SyntaxTreeToken (p_foreach_statement.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [2] = m_ref_readonly_optional = (p_foreach_statement.m_ref_readonly_optional != null) ? new ref_readonly_optional (p_foreach_statement.m_ref_readonly_optional) : null) != null) m_ref_readonly_optional.parent = this;
					if ((children [3] = m_local_variable_type = (p_foreach_statement.m_local_variable_type != null) ? new local_variable_type (p_foreach_statement.m_local_variable_type) : null) != null) m_local_variable_type.parent = this;
					if ((children [4] = m_identifier_optional = (p_foreach_statement.m_identifier_optional != null) ? new identifier_optional (p_foreach_statement.m_identifier_optional) : null) != null) m_identifier_optional.parent = this;
					if ((children [5] = m_in = (p_foreach_statement.m_in != null) ? new SyntaxTreeToken (p_foreach_statement.m_in) : null) != null) m_in.parent = this;
					if ((children [6] = m_expression = (p_foreach_statement.m_expression != null) ? new expression (p_foreach_statement.m_expression) : null) != null) m_expression.parent = this;
					if ((children [7] = m_rrb = (p_foreach_statement.m_rrb != null) ? new SyntaxTreeToken (p_foreach_statement.m_rrb) : null) != null) m_rrb.parent = this;
					if ((children [8] = m_embedded_statement = (p_foreach_statement.m_embedded_statement != null) ? new embedded_statement (p_foreach_statement.m_embedded_statement) : null) != null) m_embedded_statement.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "foreach_statement" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new foreach_statement (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_foreach?.Dispose ();
			m_lrb?.Dispose ();
			m_ref_readonly_optional?.Dispose ();
			m_local_variable_type?.Dispose ();
			m_identifier_optional?.Dispose ();
			m_in?.Dispose ();
			m_expression?.Dispose ();
			m_rrb?.Dispose ();
			m_embedded_statement?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule foreach-statement

		// Content changing function(s) associated with production(s) of syntax rule foreach-statement

		//
		// Content changing function associated with following production(s)
		// foreach-statement -> foreach '(' ref-readonly-optional local-variable-type identifier-optional in expression ')' embedded-statement

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, ref_readonly_optional p_ref_readonly_optional, local_variable_type p_local_variable_type, identifier_optional p_identifier_optional, SyntaxTreeToken p_token_2, expression p_expression, SyntaxTreeToken p_token_3, embedded_statement p_embedded_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_foreach_statement_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 9);
			children [0] = m_foreach = p_token;
			children [1] = m_lrb = p_token_1;
			children [2] = m_ref_readonly_optional = p_ref_readonly_optional;
			children [3] = m_local_variable_type = p_local_variable_type;
			children [4] = m_identifier_optional = p_identifier_optional;
			children [5] = m_in = p_token_2;
			children [6] = m_expression = p_expression;
			children [7] = m_rrb = p_token_3;
			children [8] = m_embedded_statement = p_embedded_statement;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule foreach-statement
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_foreach != null) && m_foreach.checkInclusion (element) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_ref_readonly_optional != null) && m_ref_readonly_optional.checkInclusion (element) ||
				(m_local_variable_type != null) && m_local_variable_type.checkInclusion (element) ||
				(m_identifier_optional != null) && m_identifier_optional.checkInclusion (element) ||
				(m_in != null) && m_in.checkInclusion (element) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				(m_embedded_statement != null) && m_embedded_statement.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule foreach-statement

		//
		// emit production tree node associated with any production of syntax rule foreach-statement
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_foreach_statement_1:
					// emit syntax tree node associated with production
					// foreach-statement: foreach '(' ref-readonly-optional local-variable-type identifier-optional in expression ')' embedded-statement

					s += m_foreach.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_ref_readonly_optional.Emit (depth - 1);
					s += " ";
					s += m_local_variable_type.Emit (depth - 1);
					s += " ";
					s += m_identifier_optional.Emit (depth - 1);
					s += " ";
					s += m_in.Emit (depth - 1);
					s += " ";
					s += m_expression.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
					s += " ";
					s += m_embedded_statement.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule foreach-statement
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "foreach_statement (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_foreach_statement_1:
					// emit syntax tree node associated with production
					// foreach-statement: foreach '(' ref-readonly-optional local-variable-type identifier-optional in expression ')' embedded-statement

					s += "foreach";
					s += ' ';
					s += "lrb";
					s += ' ';
					s += m_ref_readonly_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_local_variable_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_identifier_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "in";
					s += ' ';
					s += m_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
					s += ' ';
					s += m_embedded_statement.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule foreach-statement

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule foreach-statement with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			foreach_statement.production_kind kind = (foreach_statement.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case foreach_statement.production_kind.g_foreach_statement_1:
					// traverse syntax tree node associated with production
					// foreach-statement: foreach '(' ref-readonly-optional local-variable-type identifier-optional in expression ')' embedded-statement

						m_foreach.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_ref_readonly_optional.Visit (visitor, appData);
						m_local_variable_type.Visit (visitor, appData);
						m_identifier_optional.Visit (visitor, appData);
						m_in.Visit (visitor, appData);
						m_expression.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
						m_embedded_statement.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_foreach?.reparent (this);
			m_lrb?.reparent (this);
			m_ref_readonly_optional?.reparent (this);
			m_local_variable_type?.reparent (this);
			m_identifier_optional?.reparent (this);
			m_in?.reparent (this);
			m_expression?.reparent (this);
			m_rrb?.reparent (this);
			m_embedded_statement?.reparent (this);
		}

		//
		// initialize object associated with syntax rule foreach-statement
		//

		public void _init ()
		{
			m_foreach = null;
			m_lrb = null;
			m_ref_readonly_optional = null;
			m_local_variable_type = null;
			m_identifier_optional = null;
			m_in = null;
			m_expression = null;
			m_rrb = null;
			m_embedded_statement = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule foreach-statement

		// counter of all nodes associated with syntax rule foreach-statement
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule foreach-statement
		[DataMember (Name = "m_foreach")] public SyntaxTreeToken m_foreach { get; private set; }
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_ref_readonly_optional")] public ref_readonly_optional m_ref_readonly_optional { get; private set; }
		[DataMember (Name = "m_local_variable_type")] public local_variable_type m_local_variable_type { get; private set; }
		[DataMember (Name = "m_identifier_optional")] public identifier_optional m_identifier_optional { get; private set; }
		[DataMember (Name = "m_in")] public SyntaxTreeToken m_in { get; private set; }
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		[DataMember (Name = "m_embedded_statement")] public embedded_statement m_embedded_statement { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule foreach-statement

		// delegate function (callback) prototype associated with syntax rule foreach-statement
		public delegate bool foreach_statement_Callback (SyntaxTreeCallbackReason reason, foreach_statement.production_kind kind, foreach_statement p_foreach_statement);

		// event associated with syntax rule foreach-statement
		public event foreach_statement_Callback foreach_statement_Event;

		// event trigger associated with syntax rule foreach-statement
		public bool Raise_foreach_statement_Event (SyntaxTreeCallbackReason reason, foreach_statement.production_kind kind, foreach_statement p_foreach_statement)
		{
			bool? status = foreach_statement_Event?.Invoke (reason, kind, p_foreach_statement);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule foreach-statement
		//
		// traverse syntax tree node associated with any production of syntax rule foreach-statement
		//

		public void Traverse (foreach_statement p_foreach_statement)
		{
			if (p_foreach_statement.isLocked())
				return;
			p_foreach_statement.dolock();
			foreach_statement.production_kind kind = (foreach_statement.production_kind) p_foreach_statement.kind;
			p_foreach_statement.turn_reset ();
			if (Raise_foreach_statement_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_foreach_statement))
			switch (kind)
			{
				case foreach_statement.production_kind.g_foreach_statement_1:
					// traverse syntax tree node associated with production
					// foreach-statement: foreach '(' ref-readonly-optional local-variable-type identifier-optional in expression ')' embedded-statement

					if (Raise_foreach_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_foreach_statement))
						Traverse (p_foreach_statement.m_ref_readonly_optional);
					p_foreach_statement.turn_inc ();
					if (Raise_foreach_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_foreach_statement))
						Traverse (p_foreach_statement.m_local_variable_type);
					p_foreach_statement.turn_inc ();
					if (Raise_foreach_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_foreach_statement))
						Traverse (p_foreach_statement.m_identifier_optional);
					p_foreach_statement.turn_inc ();
					if (Raise_foreach_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_foreach_statement))
						Traverse (p_foreach_statement.m_expression);
					p_foreach_statement.turn_inc ();
					if (Raise_foreach_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_foreach_statement))
						Traverse (p_foreach_statement.m_embedded_statement);
					p_foreach_statement.turn_inc ();
					Raise_foreach_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_foreach_statement);
				break;
			}
			Raise_foreach_statement_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_foreach_statement);
			p_foreach_statement.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule foreach-statement
		//

		public void TraverseCommon (foreach_statement p_foreach_statement)
		{
			foreach_statement.production_kind kind = (foreach_statement.production_kind) p_foreach_statement.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_foreach_statement))
			switch (kind)
			{
				case foreach_statement.production_kind.g_foreach_statement_1:
					// traverse syntax tree node associated with production
					// foreach-statement: foreach '(' ref-readonly-optional local-variable-type identifier-optional in expression ')' embedded-statement

						TraverseCommon (p_foreach_statement.m_foreach);
						TraverseCommon (p_foreach_statement.m_lrb);
						TraverseCommon (p_foreach_statement.m_ref_readonly_optional);
						TraverseCommon (p_foreach_statement.m_local_variable_type);
						TraverseCommon (p_foreach_statement.m_identifier_optional);
						TraverseCommon (p_foreach_statement.m_in);
						TraverseCommon (p_foreach_statement.m_expression);
						TraverseCommon (p_foreach_statement.m_rrb);
						TraverseCommon (p_foreach_statement.m_embedded_statement);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_foreach_statement);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule foreach-statement

		//
		// create syntax tree node associated with production
		// foreach-statement: foreach '(' ref-readonly-optional local-variable-type identifier-optional in expression ')' embedded-statement

		//

		public foreach_statement foreach_statement_1 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, ref_readonly_optional p_ref_readonly_optional, local_variable_type p_local_variable_type, identifier_optional p_identifier_optional, SyntaxTreeToken p_token_2, expression p_expression, SyntaxTreeToken p_token_3, embedded_statement p_embedded_statement)
		{
			foreach_statement p_foreach_statement_ref = new foreach_statement(p_token, p_token_1, p_ref_readonly_optional, p_local_variable_type, p_identifier_optional, p_token_2, p_expression, p_token_3, p_embedded_statement);
			p_token.parent = p_foreach_statement_ref;
			p_token_1.parent = p_foreach_statement_ref;
			p_ref_readonly_optional.parent = p_foreach_statement_ref;
			p_local_variable_type.parent = p_foreach_statement_ref;
			p_identifier_optional.parent = p_foreach_statement_ref;
			p_token_2.parent = p_foreach_statement_ref;
			p_expression.parent = p_foreach_statement_ref;
			p_token_3.parent = p_foreach_statement_ref;
			p_embedded_statement.parent = p_foreach_statement_ref;
			Raise_foreach_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, foreach_statement.production_kind.g_foreach_statement_1, p_foreach_statement_ref);
			return p_foreach_statement_ref;
		}
		#endregion
	};
}
