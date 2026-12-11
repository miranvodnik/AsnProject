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
	// class associated with syntax rule using-statement
	//

	[DataContract]
	public class	using_statement : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule using-statement
		public enum production_kind : ushort	// enumerated production(s) of syntax rule using-statement
		{
			g_using_statement_1 = 1,	// using '(' resource-acquisition ')' embedded-statement

		};
		#endregion
		#region production markers associated with the syntax rule using-statement

		// markers associated with production: using-statement -> using '(' resource-acquisition ')' embedded-statement

		public enum production_marker_1 : ushort
		{
			m_resource_acquisition,
			m_embedded_statement,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule using-statement

		// Constructor declaration(s) associated with production(s) of syntax rule using-statement

		//
		// Constructor associated with the following production(s)
		// using-statement -> using '(' resource-acquisition ')' embedded-statement

		//

		public using_statement (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, resource_acquisition p_resource_acquisition, SyntaxTreeToken p_token_2, embedded_statement p_embedded_statement) : base ((uint) ProductionID._using_statement_ID, (uint) production_kind.g_using_statement_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children[0] = m_using = p_token;
			children[1] = m_lrb = p_token_1;
			children[2] = m_resource_acquisition = p_resource_acquisition;
			children[3] = m_rrb = p_token_2;
			children[4] = m_embedded_statement = p_embedded_statement;
		}

		public using_statement () { }

		// Copy constructor

		public using_statement (using_statement p_using_statement) : base (p_using_statement.id, p_using_statement.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_using_statement.appInfo;
			switch ((production_kind) p_using_statement.kind)
			{
				case production_kind.g_using_statement_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
					if ((children [0] = m_using = (p_using_statement.m_using != null) ? new SyntaxTreeToken (p_using_statement.m_using) : null) != null) m_using.parent = this;
					if ((children [1] = m_lrb = (p_using_statement.m_lrb != null) ? new SyntaxTreeToken (p_using_statement.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [2] = m_resource_acquisition = (p_using_statement.m_resource_acquisition != null) ? new resource_acquisition (p_using_statement.m_resource_acquisition) : null) != null) m_resource_acquisition.parent = this;
					if ((children [3] = m_rrb = (p_using_statement.m_rrb != null) ? new SyntaxTreeToken (p_using_statement.m_rrb) : null) != null) m_rrb.parent = this;
					if ((children [4] = m_embedded_statement = (p_using_statement.m_embedded_statement != null) ? new embedded_statement (p_using_statement.m_embedded_statement) : null) != null) m_embedded_statement.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "using_statement" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new using_statement (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_using?.Dispose ();
			m_lrb?.Dispose ();
			m_resource_acquisition?.Dispose ();
			m_rrb?.Dispose ();
			m_embedded_statement?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule using-statement

		// Content changing function(s) associated with production(s) of syntax rule using-statement

		//
		// Content changing function associated with following production(s)
		// using-statement -> using '(' resource-acquisition ')' embedded-statement

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, resource_acquisition p_resource_acquisition, SyntaxTreeToken p_token_2, embedded_statement p_embedded_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_using_statement_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children [0] = m_using = p_token;
			children [1] = m_lrb = p_token_1;
			children [2] = m_resource_acquisition = p_resource_acquisition;
			children [3] = m_rrb = p_token_2;
			children [4] = m_embedded_statement = p_embedded_statement;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule using-statement
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_using != null) && m_using.checkInclusion (element) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_resource_acquisition != null) && m_resource_acquisition.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				(m_embedded_statement != null) && m_embedded_statement.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule using-statement

		//
		// emit production tree node associated with any production of syntax rule using-statement
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_using_statement_1:
					// emit syntax tree node associated with production
					// using-statement: using '(' resource-acquisition ')' embedded-statement

					s += m_using.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_resource_acquisition.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
					s += " ";
					s += m_embedded_statement.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule using-statement
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "using_statement (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_using_statement_1:
					// emit syntax tree node associated with production
					// using-statement: using '(' resource-acquisition ')' embedded-statement

					s += "using";
					s += ' ';
					s += "lrb";
					s += ' ';
					s += m_resource_acquisition.EmitProductionTree (depth - 1);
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
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule using-statement

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule using-statement with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			using_statement.production_kind kind = (using_statement.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case using_statement.production_kind.g_using_statement_1:
					// traverse syntax tree node associated with production
					// using-statement: using '(' resource-acquisition ')' embedded-statement

						m_using.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_resource_acquisition.Visit (visitor, appData);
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

			m_using?.reparent (this);
			m_lrb?.reparent (this);
			m_resource_acquisition?.reparent (this);
			m_rrb?.reparent (this);
			m_embedded_statement?.reparent (this);
		}

		//
		// initialize object associated with syntax rule using-statement
		//

		public void _init ()
		{
			m_using = null;
			m_lrb = null;
			m_resource_acquisition = null;
			m_rrb = null;
			m_embedded_statement = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule using-statement

		// counter of all nodes associated with syntax rule using-statement
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule using-statement
		[DataMember (Name = "m_using")] public SyntaxTreeToken m_using { get; private set; }
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_resource_acquisition")] public resource_acquisition m_resource_acquisition { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		[DataMember (Name = "m_embedded_statement")] public embedded_statement m_embedded_statement { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule using-statement

		// delegate function (callback) prototype associated with syntax rule using-statement
		public delegate bool using_statement_Callback (SyntaxTreeCallbackReason reason, using_statement.production_kind kind, using_statement p_using_statement);

		// event associated with syntax rule using-statement
		public event using_statement_Callback using_statement_Event;

		// event trigger associated with syntax rule using-statement
		public bool Raise_using_statement_Event (SyntaxTreeCallbackReason reason, using_statement.production_kind kind, using_statement p_using_statement)
		{
			bool? status = using_statement_Event?.Invoke (reason, kind, p_using_statement);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule using-statement
		//
		// traverse syntax tree node associated with any production of syntax rule using-statement
		//

		public void Traverse (using_statement p_using_statement)
		{
			if (p_using_statement.isLocked())
				return;
			p_using_statement.dolock();
			using_statement.production_kind kind = (using_statement.production_kind) p_using_statement.kind;
			p_using_statement.turn_reset ();
			if (Raise_using_statement_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_using_statement))
			switch (kind)
			{
				case using_statement.production_kind.g_using_statement_1:
					// traverse syntax tree node associated with production
					// using-statement: using '(' resource-acquisition ')' embedded-statement

					if (Raise_using_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_using_statement))
						Traverse (p_using_statement.m_resource_acquisition);
					p_using_statement.turn_inc ();
					if (Raise_using_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_using_statement))
						Traverse (p_using_statement.m_embedded_statement);
					p_using_statement.turn_inc ();
					Raise_using_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_using_statement);
				break;
			}
			Raise_using_statement_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_using_statement);
			p_using_statement.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule using-statement
		//

		public void TraverseCommon (using_statement p_using_statement)
		{
			using_statement.production_kind kind = (using_statement.production_kind) p_using_statement.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_using_statement))
			switch (kind)
			{
				case using_statement.production_kind.g_using_statement_1:
					// traverse syntax tree node associated with production
					// using-statement: using '(' resource-acquisition ')' embedded-statement

						TraverseCommon (p_using_statement.m_using);
						TraverseCommon (p_using_statement.m_lrb);
						TraverseCommon (p_using_statement.m_resource_acquisition);
						TraverseCommon (p_using_statement.m_rrb);
						TraverseCommon (p_using_statement.m_embedded_statement);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_using_statement);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule using-statement

		//
		// create syntax tree node associated with production
		// using-statement: using '(' resource-acquisition ')' embedded-statement

		//

		public using_statement using_statement_1 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, resource_acquisition p_resource_acquisition, SyntaxTreeToken p_token_2, embedded_statement p_embedded_statement)
		{
			using_statement p_using_statement_ref = new using_statement(p_token, p_token_1, p_resource_acquisition, p_token_2, p_embedded_statement);
			p_token.parent = p_using_statement_ref;
			p_token_1.parent = p_using_statement_ref;
			p_resource_acquisition.parent = p_using_statement_ref;
			p_token_2.parent = p_using_statement_ref;
			p_embedded_statement.parent = p_using_statement_ref;
			Raise_using_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, using_statement.production_kind.g_using_statement_1, p_using_statement_ref);
			return p_using_statement_ref;
		}
		#endregion
	};
}
