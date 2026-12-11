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
	// class associated with syntax rule fixed-statement
	//

	[DataContract]
	public class	fixed_statement : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule fixed-statement
		public enum production_kind : ushort	// enumerated production(s) of syntax rule fixed-statement
		{
			g_fixed_statement_1 = 1,	// fixed '(' pointer-type fixed-pointer-declarators ')' embedded-statement

		};
		#endregion
		#region production markers associated with the syntax rule fixed-statement

		// markers associated with production: fixed-statement -> fixed '(' pointer-type fixed-pointer-declarators ')' embedded-statement

		public enum production_marker_1 : ushort
		{
			m_pointer_type,
			m_fixed_pointer_declarators,
			m_embedded_statement,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule fixed-statement

		// Constructor declaration(s) associated with production(s) of syntax rule fixed-statement

		//
		// Constructor associated with the following production(s)
		// fixed-statement -> fixed '(' pointer-type fixed-pointer-declarators ')' embedded-statement

		//

		public fixed_statement (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, pointer_type p_pointer_type, fixed_pointer_declarators p_fixed_pointer_declarators, SyntaxTreeToken p_token_2, embedded_statement p_embedded_statement) : base ((uint) ProductionID._fixed_statement_ID, (uint) production_kind.g_fixed_statement_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
			children[0] = m_fixed = p_token;
			children[1] = m_lrb = p_token_1;
			children[2] = m_pointer_type = p_pointer_type;
			children[3] = m_fixed_pointer_declarators = p_fixed_pointer_declarators;
			children[4] = m_rrb = p_token_2;
			children[5] = m_embedded_statement = p_embedded_statement;
		}

		public fixed_statement () { }

		// Copy constructor

		public fixed_statement (fixed_statement p_fixed_statement) : base (p_fixed_statement.id, p_fixed_statement.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_fixed_statement.appInfo;
			switch ((production_kind) p_fixed_statement.kind)
			{
				case production_kind.g_fixed_statement_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
					if ((children [0] = m_fixed = (p_fixed_statement.m_fixed != null) ? new SyntaxTreeToken (p_fixed_statement.m_fixed) : null) != null) m_fixed.parent = this;
					if ((children [1] = m_lrb = (p_fixed_statement.m_lrb != null) ? new SyntaxTreeToken (p_fixed_statement.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [2] = m_pointer_type = (p_fixed_statement.m_pointer_type != null) ? new pointer_type (p_fixed_statement.m_pointer_type) : null) != null) m_pointer_type.parent = this;
					if ((children [3] = m_fixed_pointer_declarators = (p_fixed_statement.m_fixed_pointer_declarators != null) ? new fixed_pointer_declarators (p_fixed_statement.m_fixed_pointer_declarators) : null) != null) m_fixed_pointer_declarators.parent = this;
					if ((children [4] = m_rrb = (p_fixed_statement.m_rrb != null) ? new SyntaxTreeToken (p_fixed_statement.m_rrb) : null) != null) m_rrb.parent = this;
					if ((children [5] = m_embedded_statement = (p_fixed_statement.m_embedded_statement != null) ? new embedded_statement (p_fixed_statement.m_embedded_statement) : null) != null) m_embedded_statement.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "fixed_statement" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new fixed_statement (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_fixed?.Dispose ();
			m_lrb?.Dispose ();
			m_pointer_type?.Dispose ();
			m_fixed_pointer_declarators?.Dispose ();
			m_rrb?.Dispose ();
			m_embedded_statement?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule fixed-statement

		// Content changing function(s) associated with production(s) of syntax rule fixed-statement

		//
		// Content changing function associated with following production(s)
		// fixed-statement -> fixed '(' pointer-type fixed-pointer-declarators ')' embedded-statement

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, pointer_type p_pointer_type, fixed_pointer_declarators p_fixed_pointer_declarators, SyntaxTreeToken p_token_2, embedded_statement p_embedded_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_fixed_statement_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
			children [0] = m_fixed = p_token;
			children [1] = m_lrb = p_token_1;
			children [2] = m_pointer_type = p_pointer_type;
			children [3] = m_fixed_pointer_declarators = p_fixed_pointer_declarators;
			children [4] = m_rrb = p_token_2;
			children [5] = m_embedded_statement = p_embedded_statement;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule fixed-statement
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_fixed != null) && m_fixed.checkInclusion (element) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_pointer_type != null) && m_pointer_type.checkInclusion (element) ||
				(m_fixed_pointer_declarators != null) && m_fixed_pointer_declarators.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				(m_embedded_statement != null) && m_embedded_statement.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule fixed-statement

		//
		// emit production tree node associated with any production of syntax rule fixed-statement
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_fixed_statement_1:
					// emit syntax tree node associated with production
					// fixed-statement: fixed '(' pointer-type fixed-pointer-declarators ')' embedded-statement

					s += m_fixed.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_pointer_type.Emit (depth - 1);
					s += " ";
					s += m_fixed_pointer_declarators.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
					s += " ";
					s += m_embedded_statement.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule fixed-statement
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "fixed_statement (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_fixed_statement_1:
					// emit syntax tree node associated with production
					// fixed-statement: fixed '(' pointer-type fixed-pointer-declarators ')' embedded-statement

					s += "fixed";
					s += ' ';
					s += "lrb";
					s += ' ';
					s += m_pointer_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_fixed_pointer_declarators.EmitProductionTree (depth - 1);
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
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule fixed-statement

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule fixed-statement with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			fixed_statement.production_kind kind = (fixed_statement.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case fixed_statement.production_kind.g_fixed_statement_1:
					// traverse syntax tree node associated with production
					// fixed-statement: fixed '(' pointer-type fixed-pointer-declarators ')' embedded-statement

						m_fixed.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_pointer_type.Visit (visitor, appData);
						m_fixed_pointer_declarators.Visit (visitor, appData);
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

			m_fixed?.reparent (this);
			m_lrb?.reparent (this);
			m_pointer_type?.reparent (this);
			m_fixed_pointer_declarators?.reparent (this);
			m_rrb?.reparent (this);
			m_embedded_statement?.reparent (this);
		}

		//
		// initialize object associated with syntax rule fixed-statement
		//

		public void _init ()
		{
			m_fixed = null;
			m_lrb = null;
			m_pointer_type = null;
			m_fixed_pointer_declarators = null;
			m_rrb = null;
			m_embedded_statement = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule fixed-statement

		// counter of all nodes associated with syntax rule fixed-statement
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule fixed-statement
		[DataMember (Name = "m_fixed")] public SyntaxTreeToken m_fixed { get; private set; }
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_pointer_type")] public pointer_type m_pointer_type { get; private set; }
		[DataMember (Name = "m_fixed_pointer_declarators")] public fixed_pointer_declarators m_fixed_pointer_declarators { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		[DataMember (Name = "m_embedded_statement")] public embedded_statement m_embedded_statement { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule fixed-statement

		// delegate function (callback) prototype associated with syntax rule fixed-statement
		public delegate bool fixed_statement_Callback (SyntaxTreeCallbackReason reason, fixed_statement.production_kind kind, fixed_statement p_fixed_statement);

		// event associated with syntax rule fixed-statement
		public event fixed_statement_Callback fixed_statement_Event;

		// event trigger associated with syntax rule fixed-statement
		public bool Raise_fixed_statement_Event (SyntaxTreeCallbackReason reason, fixed_statement.production_kind kind, fixed_statement p_fixed_statement)
		{
			bool? status = fixed_statement_Event?.Invoke (reason, kind, p_fixed_statement);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule fixed-statement
		//
		// traverse syntax tree node associated with any production of syntax rule fixed-statement
		//

		public void Traverse (fixed_statement p_fixed_statement)
		{
			if (p_fixed_statement.isLocked())
				return;
			p_fixed_statement.dolock();
			fixed_statement.production_kind kind = (fixed_statement.production_kind) p_fixed_statement.kind;
			p_fixed_statement.turn_reset ();
			if (Raise_fixed_statement_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_fixed_statement))
			switch (kind)
			{
				case fixed_statement.production_kind.g_fixed_statement_1:
					// traverse syntax tree node associated with production
					// fixed-statement: fixed '(' pointer-type fixed-pointer-declarators ')' embedded-statement

					if (Raise_fixed_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_fixed_statement))
						Traverse (p_fixed_statement.m_pointer_type);
					p_fixed_statement.turn_inc ();
					if (Raise_fixed_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_fixed_statement))
						Traverse (p_fixed_statement.m_fixed_pointer_declarators);
					p_fixed_statement.turn_inc ();
					if (Raise_fixed_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_fixed_statement))
						Traverse (p_fixed_statement.m_embedded_statement);
					p_fixed_statement.turn_inc ();
					Raise_fixed_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_fixed_statement);
				break;
			}
			Raise_fixed_statement_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_fixed_statement);
			p_fixed_statement.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule fixed-statement
		//

		public void TraverseCommon (fixed_statement p_fixed_statement)
		{
			fixed_statement.production_kind kind = (fixed_statement.production_kind) p_fixed_statement.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_fixed_statement))
			switch (kind)
			{
				case fixed_statement.production_kind.g_fixed_statement_1:
					// traverse syntax tree node associated with production
					// fixed-statement: fixed '(' pointer-type fixed-pointer-declarators ')' embedded-statement

						TraverseCommon (p_fixed_statement.m_fixed);
						TraverseCommon (p_fixed_statement.m_lrb);
						TraverseCommon (p_fixed_statement.m_pointer_type);
						TraverseCommon (p_fixed_statement.m_fixed_pointer_declarators);
						TraverseCommon (p_fixed_statement.m_rrb);
						TraverseCommon (p_fixed_statement.m_embedded_statement);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_fixed_statement);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule fixed-statement

		//
		// create syntax tree node associated with production
		// fixed-statement: fixed '(' pointer-type fixed-pointer-declarators ')' embedded-statement

		//

		public fixed_statement fixed_statement_1 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, pointer_type p_pointer_type, fixed_pointer_declarators p_fixed_pointer_declarators, SyntaxTreeToken p_token_2, embedded_statement p_embedded_statement)
		{
			fixed_statement p_fixed_statement_ref = new fixed_statement(p_token, p_token_1, p_pointer_type, p_fixed_pointer_declarators, p_token_2, p_embedded_statement);
			p_token.parent = p_fixed_statement_ref;
			p_token_1.parent = p_fixed_statement_ref;
			p_pointer_type.parent = p_fixed_statement_ref;
			p_fixed_pointer_declarators.parent = p_fixed_statement_ref;
			p_token_2.parent = p_fixed_statement_ref;
			p_embedded_statement.parent = p_fixed_statement_ref;
			Raise_fixed_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, fixed_statement.production_kind.g_fixed_statement_1, p_fixed_statement_ref);
			return p_fixed_statement_ref;
		}
		#endregion
	};
}
