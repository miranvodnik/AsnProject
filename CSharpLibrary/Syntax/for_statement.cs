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
	// class associated with syntax rule for-statement
	//

	[DataContract]
	public class	for_statement : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule for-statement
		public enum production_kind : ushort	// enumerated production(s) of syntax rule for-statement
		{
			g_for_statement_1 = 1,	// for '(' for-initializer-optional ';' for-condition-optional ';' for-iterator-optional ')' embedded-statement

		};
		#endregion
		#region production markers associated with the syntax rule for-statement

		// markers associated with production: for-statement -> for '(' for-initializer-optional ';' for-condition-optional ';' for-iterator-optional ')' embedded-statement

		public enum production_marker_1 : ushort
		{
			m_for_initializer_optional,
			m_for_condition_optional,
			m_for_iterator_optional,
			m_embedded_statement,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule for-statement

		// Constructor declaration(s) associated with production(s) of syntax rule for-statement

		//
		// Constructor associated with the following production(s)
		// for-statement -> for '(' for-initializer-optional ';' for-condition-optional ';' for-iterator-optional ')' embedded-statement

		//

		public for_statement (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, for_initializer_optional p_for_initializer_optional, SyntaxTreeToken p_token_2, for_condition_optional p_for_condition_optional, SyntaxTreeToken p_token_3, for_iterator_optional p_for_iterator_optional, SyntaxTreeToken p_token_4, embedded_statement p_embedded_statement) : base ((uint) ProductionID._for_statement_ID, (uint) production_kind.g_for_statement_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 9);
			children[0] = m_for = p_token;
			children[1] = m_lrb = p_token_1;
			children[2] = m_for_initializer_optional = p_for_initializer_optional;
			children[3] = m_semicolon = p_token_2;
			children[4] = m_for_condition_optional = p_for_condition_optional;
			children[5] = m_semicolon_1 = p_token_3;
			children[6] = m_for_iterator_optional = p_for_iterator_optional;
			children[7] = m_rrb = p_token_4;
			children[8] = m_embedded_statement = p_embedded_statement;
		}

		public for_statement () { }

		// Copy constructor

		public for_statement (for_statement p_for_statement) : base (p_for_statement.id, p_for_statement.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_for_statement.appInfo;
			switch ((production_kind) p_for_statement.kind)
			{
				case production_kind.g_for_statement_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 9);
					if ((children [0] = m_for = (p_for_statement.m_for != null) ? new SyntaxTreeToken (p_for_statement.m_for) : null) != null) m_for.parent = this;
					if ((children [1] = m_lrb = (p_for_statement.m_lrb != null) ? new SyntaxTreeToken (p_for_statement.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [2] = m_for_initializer_optional = (p_for_statement.m_for_initializer_optional != null) ? new for_initializer_optional (p_for_statement.m_for_initializer_optional) : null) != null) m_for_initializer_optional.parent = this;
					if ((children [3] = m_semicolon = (p_for_statement.m_semicolon != null) ? new SyntaxTreeToken (p_for_statement.m_semicolon) : null) != null) m_semicolon.parent = this;
					if ((children [4] = m_for_condition_optional = (p_for_statement.m_for_condition_optional != null) ? new for_condition_optional (p_for_statement.m_for_condition_optional) : null) != null) m_for_condition_optional.parent = this;
					if ((children [5] = m_semicolon_1 = (p_for_statement.m_semicolon_1 != null) ? new SyntaxTreeToken (p_for_statement.m_semicolon_1) : null) != null) m_semicolon_1.parent = this;
					if ((children [6] = m_for_iterator_optional = (p_for_statement.m_for_iterator_optional != null) ? new for_iterator_optional (p_for_statement.m_for_iterator_optional) : null) != null) m_for_iterator_optional.parent = this;
					if ((children [7] = m_rrb = (p_for_statement.m_rrb != null) ? new SyntaxTreeToken (p_for_statement.m_rrb) : null) != null) m_rrb.parent = this;
					if ((children [8] = m_embedded_statement = (p_for_statement.m_embedded_statement != null) ? new embedded_statement (p_for_statement.m_embedded_statement) : null) != null) m_embedded_statement.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "for_statement" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new for_statement (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_for?.Dispose ();
			m_lrb?.Dispose ();
			m_for_initializer_optional?.Dispose ();
			m_semicolon?.Dispose ();
			m_semicolon_1?.Dispose ();
			m_for_condition_optional?.Dispose ();
			m_for_iterator_optional?.Dispose ();
			m_rrb?.Dispose ();
			m_embedded_statement?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule for-statement

		// Content changing function(s) associated with production(s) of syntax rule for-statement

		//
		// Content changing function associated with following production(s)
		// for-statement -> for '(' for-initializer-optional ';' for-condition-optional ';' for-iterator-optional ')' embedded-statement

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, for_initializer_optional p_for_initializer_optional, SyntaxTreeToken p_token_2, for_condition_optional p_for_condition_optional, SyntaxTreeToken p_token_3, for_iterator_optional p_for_iterator_optional, SyntaxTreeToken p_token_4, embedded_statement p_embedded_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_for_statement_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 9);
			children [0] = m_for = p_token;
			children [1] = m_lrb = p_token_1;
			children [2] = m_for_initializer_optional = p_for_initializer_optional;
			children [3] = m_semicolon = p_token_2;
			children [4] = m_for_condition_optional = p_for_condition_optional;
			children [5] = m_semicolon_1 = p_token_3;
			children [6] = m_for_iterator_optional = p_for_iterator_optional;
			children [7] = m_rrb = p_token_4;
			children [8] = m_embedded_statement = p_embedded_statement;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule for-statement
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_for != null) && m_for.checkInclusion (element) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_for_initializer_optional != null) && m_for_initializer_optional.checkInclusion (element) ||
				(m_semicolon != null) && m_semicolon.checkInclusion (element) ||
				(m_semicolon_1 != null) && m_semicolon_1.checkInclusion (element) ||
				(m_for_condition_optional != null) && m_for_condition_optional.checkInclusion (element) ||
				(m_for_iterator_optional != null) && m_for_iterator_optional.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				(m_embedded_statement != null) && m_embedded_statement.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule for-statement

		//
		// emit production tree node associated with any production of syntax rule for-statement
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_for_statement_1:
					// emit syntax tree node associated with production
					// for-statement: for '(' for-initializer-optional ';' for-condition-optional ';' for-iterator-optional ')' embedded-statement

					s += m_for.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_for_initializer_optional.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
					s += " ";
					s += m_for_condition_optional.Emit (depth - 1);
					s += " ";
					s += m_semicolon_1.Emit (depth - 1);
					s += " ";
					s += m_for_iterator_optional.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
					s += " ";
					s += m_embedded_statement.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule for-statement
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "for_statement (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_for_statement_1:
					// emit syntax tree node associated with production
					// for-statement: for '(' for-initializer-optional ';' for-condition-optional ';' for-iterator-optional ')' embedded-statement

					s += "for";
					s += ' ';
					s += "lrb";
					s += ' ';
					s += m_for_initializer_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "semicolon";
					s += ' ';
					s += m_for_condition_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "semicolon";
					s += ' ';
					s += m_for_iterator_optional.EmitProductionTree (depth - 1);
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
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule for-statement

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule for-statement with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			for_statement.production_kind kind = (for_statement.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case for_statement.production_kind.g_for_statement_1:
					// traverse syntax tree node associated with production
					// for-statement: for '(' for-initializer-optional ';' for-condition-optional ';' for-iterator-optional ')' embedded-statement

						m_for.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_for_initializer_optional.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
						m_for_condition_optional.Visit (visitor, appData);
						m_semicolon_1.Visit (visitor, appData);
						m_for_iterator_optional.Visit (visitor, appData);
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

			m_for?.reparent (this);
			m_lrb?.reparent (this);
			m_for_initializer_optional?.reparent (this);
			m_semicolon?.reparent (this);
			m_semicolon_1?.reparent (this);

			m_for_condition_optional?.reparent (this);
			m_for_iterator_optional?.reparent (this);
			m_rrb?.reparent (this);
			m_embedded_statement?.reparent (this);
		}

		//
		// initialize object associated with syntax rule for-statement
		//

		public void _init ()
		{
			m_for = null;
			m_lrb = null;
			m_for_initializer_optional = null;
			m_semicolon = null;
			m_semicolon_1 = null;
			m_for_condition_optional = null;
			m_for_iterator_optional = null;
			m_rrb = null;
			m_embedded_statement = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule for-statement

		// counter of all nodes associated with syntax rule for-statement
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule for-statement
		[DataMember (Name = "m_for")] public SyntaxTreeToken m_for { get; private set; }
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_for_initializer_optional")] public for_initializer_optional m_for_initializer_optional { get; private set; }
		[DataMember (Name = "m_semicolon")] public SyntaxTreeToken m_semicolon { get; private set; }
		[DataMember (Name = "m_semicolon_1")] public SyntaxTreeToken m_semicolon_1 { get; private set; }
		[DataMember (Name = "m_for_condition_optional")] public for_condition_optional m_for_condition_optional { get; private set; }
		[DataMember (Name = "m_for_iterator_optional")] public for_iterator_optional m_for_iterator_optional { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		[DataMember (Name = "m_embedded_statement")] public embedded_statement m_embedded_statement { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule for-statement

		// delegate function (callback) prototype associated with syntax rule for-statement
		public delegate bool for_statement_Callback (SyntaxTreeCallbackReason reason, for_statement.production_kind kind, for_statement p_for_statement);

		// event associated with syntax rule for-statement
		public event for_statement_Callback for_statement_Event;

		// event trigger associated with syntax rule for-statement
		public bool Raise_for_statement_Event (SyntaxTreeCallbackReason reason, for_statement.production_kind kind, for_statement p_for_statement)
		{
			bool? status = for_statement_Event?.Invoke (reason, kind, p_for_statement);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule for-statement
		//
		// traverse syntax tree node associated with any production of syntax rule for-statement
		//

		public void Traverse (for_statement p_for_statement)
		{
			if (p_for_statement.isLocked())
				return;
			p_for_statement.dolock();
			for_statement.production_kind kind = (for_statement.production_kind) p_for_statement.kind;
			p_for_statement.turn_reset ();
			if (Raise_for_statement_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_for_statement))
			switch (kind)
			{
				case for_statement.production_kind.g_for_statement_1:
					// traverse syntax tree node associated with production
					// for-statement: for '(' for-initializer-optional ';' for-condition-optional ';' for-iterator-optional ')' embedded-statement

					if (Raise_for_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_for_statement))
						Traverse (p_for_statement.m_for_initializer_optional);
					p_for_statement.turn_inc ();
					if (Raise_for_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_for_statement))
						Traverse (p_for_statement.m_for_condition_optional);
					p_for_statement.turn_inc ();
					if (Raise_for_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_for_statement))
						Traverse (p_for_statement.m_for_iterator_optional);
					p_for_statement.turn_inc ();
					if (Raise_for_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_for_statement))
						Traverse (p_for_statement.m_embedded_statement);
					p_for_statement.turn_inc ();
					Raise_for_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_for_statement);
				break;
			}
			Raise_for_statement_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_for_statement);
			p_for_statement.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule for-statement
		//

		public void TraverseCommon (for_statement p_for_statement)
		{
			for_statement.production_kind kind = (for_statement.production_kind) p_for_statement.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_for_statement))
			switch (kind)
			{
				case for_statement.production_kind.g_for_statement_1:
					// traverse syntax tree node associated with production
					// for-statement: for '(' for-initializer-optional ';' for-condition-optional ';' for-iterator-optional ')' embedded-statement

						TraverseCommon (p_for_statement.m_for);
						TraverseCommon (p_for_statement.m_lrb);
						TraverseCommon (p_for_statement.m_for_initializer_optional);
						TraverseCommon (p_for_statement.m_semicolon);
						TraverseCommon (p_for_statement.m_for_condition_optional);
						TraverseCommon (p_for_statement.m_semicolon_1);
						TraverseCommon (p_for_statement.m_for_iterator_optional);
						TraverseCommon (p_for_statement.m_rrb);
						TraverseCommon (p_for_statement.m_embedded_statement);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_for_statement);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule for-statement

		//
		// create syntax tree node associated with production
		// for-statement: for '(' for-initializer-optional ';' for-condition-optional ';' for-iterator-optional ')' embedded-statement

		//

		public for_statement for_statement_1 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, for_initializer_optional p_for_initializer_optional, SyntaxTreeToken p_token_2, for_condition_optional p_for_condition_optional, SyntaxTreeToken p_token_3, for_iterator_optional p_for_iterator_optional, SyntaxTreeToken p_token_4, embedded_statement p_embedded_statement)
		{
			for_statement p_for_statement_ref = new for_statement(p_token, p_token_1, p_for_initializer_optional, p_token_2, p_for_condition_optional, p_token_3, p_for_iterator_optional, p_token_4, p_embedded_statement);
			p_token.parent = p_for_statement_ref;
			p_token_1.parent = p_for_statement_ref;
			p_for_initializer_optional.parent = p_for_statement_ref;
			p_token_2.parent = p_for_statement_ref;
			p_for_condition_optional.parent = p_for_statement_ref;
			p_token_3.parent = p_for_statement_ref;
			p_for_iterator_optional.parent = p_for_statement_ref;
			p_token_4.parent = p_for_statement_ref;
			p_embedded_statement.parent = p_for_statement_ref;
			Raise_for_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, for_statement.production_kind.g_for_statement_1, p_for_statement_ref);
			return p_for_statement_ref;
		}
		#endregion
	};
}
