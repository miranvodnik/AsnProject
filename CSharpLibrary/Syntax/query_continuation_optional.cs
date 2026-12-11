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
	// class associated with syntax rule query-continuation-optional
	//

	[DataContract]
	public class	query_continuation_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule query-continuation-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule query-continuation-optional
		{
			g_query_continuation_optional_1 = 1,	// %empty

			g_query_continuation_optional_2 = 2,	// query-continuation

		};
		#endregion
		#region production markers associated with the syntax rule query-continuation-optional

		// markers associated with production: query-continuation-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: query-continuation-optional -> query-continuation

		public enum production_marker_2 : ushort
		{
			m_query_continuation,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule query-continuation-optional

		// Constructor declaration(s) associated with production(s) of syntax rule query-continuation-optional

		//
		// Constructor associated with the following production(s)
		// query-continuation-optional -> %empty

		//

		public query_continuation_optional () : base ((uint) ProductionID._query_continuation_optional_ID, (uint) production_kind.g_query_continuation_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// query-continuation-optional -> query-continuation

		//

		public query_continuation_optional (query_continuation p_query_continuation) : base ((uint) ProductionID._query_continuation_optional_ID, (uint) production_kind.g_query_continuation_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_query_continuation = p_query_continuation;
		}

		// Copy constructor

		public query_continuation_optional (query_continuation_optional p_query_continuation_optional) : base (p_query_continuation_optional.id, p_query_continuation_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_query_continuation_optional.appInfo;
			switch ((production_kind) p_query_continuation_optional.kind)
			{
				case production_kind.g_query_continuation_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_query_continuation_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_query_continuation = (p_query_continuation_optional.m_query_continuation != null) ? new query_continuation (p_query_continuation_optional.m_query_continuation) : null) != null) m_query_continuation.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "query_continuation_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new query_continuation_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_query_continuation?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule query-continuation-optional

		// Content changing function(s) associated with production(s) of syntax rule query-continuation-optional

		//
		// Content changing function associated with following production(s)
		// query-continuation-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_query_continuation_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// query-continuation-optional -> query-continuation

		//

		public void change(query_continuation p_query_continuation)
		{
			_init ();
			this.kind = (uint) production_kind.g_query_continuation_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_query_continuation = p_query_continuation;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule query-continuation-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_query_continuation != null) && m_query_continuation.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule query-continuation-optional

		//
		// emit production tree node associated with any production of syntax rule query-continuation-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_query_continuation_optional_1:
					// emit syntax tree node associated with production
					// query-continuation-optional: %empty

				break;
				case production_kind.g_query_continuation_optional_2:
					// emit syntax tree node associated with production
					// query-continuation-optional: query-continuation

					s += m_query_continuation.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule query-continuation-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "query_continuation_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_query_continuation_optional_1:
					// emit syntax tree node associated with production
					// query-continuation-optional: %empty

				break;
				case production_kind.g_query_continuation_optional_2:
					// emit syntax tree node associated with production
					// query-continuation-optional: query-continuation

					s += m_query_continuation.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule query-continuation-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule query-continuation-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			query_continuation_optional.production_kind kind = (query_continuation_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case query_continuation_optional.production_kind.g_query_continuation_optional_1:
					// traverse syntax tree node associated with production
					// query-continuation-optional: %empty

				break;
				case query_continuation_optional.production_kind.g_query_continuation_optional_2:
					// traverse syntax tree node associated with production
					// query-continuation-optional: query-continuation

						m_query_continuation.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_query_continuation?.reparent (this);
		}

		//
		// initialize object associated with syntax rule query-continuation-optional
		//

		public void _init ()
		{
			m_query_continuation = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule query-continuation-optional

		// counter of all nodes associated with syntax rule query-continuation-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule query-continuation-optional
		[DataMember (Name = "m_query_continuation")] public query_continuation m_query_continuation { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule query-continuation-optional

		// delegate function (callback) prototype associated with syntax rule query-continuation-optional
		public delegate bool query_continuation_optional_Callback (SyntaxTreeCallbackReason reason, query_continuation_optional.production_kind kind, query_continuation_optional p_query_continuation_optional);

		// event associated with syntax rule query-continuation-optional
		public event query_continuation_optional_Callback query_continuation_optional_Event;

		// event trigger associated with syntax rule query-continuation-optional
		public bool Raise_query_continuation_optional_Event (SyntaxTreeCallbackReason reason, query_continuation_optional.production_kind kind, query_continuation_optional p_query_continuation_optional)
		{
			bool? status = query_continuation_optional_Event?.Invoke (reason, kind, p_query_continuation_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule query-continuation-optional
		//
		// traverse syntax tree node associated with any production of syntax rule query-continuation-optional
		//

		public void Traverse (query_continuation_optional p_query_continuation_optional)
		{
			if (p_query_continuation_optional.isLocked())
				return;
			p_query_continuation_optional.dolock();
			query_continuation_optional.production_kind kind = (query_continuation_optional.production_kind) p_query_continuation_optional.kind;
			p_query_continuation_optional.turn_reset ();
			if (Raise_query_continuation_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_query_continuation_optional))
			switch (kind)
			{
				case query_continuation_optional.production_kind.g_query_continuation_optional_1:
					// traverse syntax tree node associated with production
					// query-continuation-optional: %empty

				break;
				case query_continuation_optional.production_kind.g_query_continuation_optional_2:
					// traverse syntax tree node associated with production
					// query-continuation-optional: query-continuation

					if (Raise_query_continuation_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_query_continuation_optional))
						Traverse (p_query_continuation_optional.m_query_continuation);
					p_query_continuation_optional.turn_inc ();
					Raise_query_continuation_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_query_continuation_optional);
				break;
			}
			Raise_query_continuation_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_query_continuation_optional);
			p_query_continuation_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule query-continuation-optional
		//

		public void TraverseCommon (query_continuation_optional p_query_continuation_optional)
		{
			query_continuation_optional.production_kind kind = (query_continuation_optional.production_kind) p_query_continuation_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_query_continuation_optional))
			switch (kind)
			{
				case query_continuation_optional.production_kind.g_query_continuation_optional_1:
					// traverse syntax tree node associated with production
					// query-continuation-optional: %empty

				break;
				case query_continuation_optional.production_kind.g_query_continuation_optional_2:
					// traverse syntax tree node associated with production
					// query-continuation-optional: query-continuation

						TraverseCommon (p_query_continuation_optional.m_query_continuation);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_query_continuation_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule query-continuation-optional

		//
		// create syntax tree node associated with production
		// query-continuation-optional: %empty

		//

		public query_continuation_optional query_continuation_optional_1 ()
		{
			query_continuation_optional p_query_continuation_optional_ref = new query_continuation_optional();
			Raise_query_continuation_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, query_continuation_optional.production_kind.g_query_continuation_optional_1, p_query_continuation_optional_ref);
			return p_query_continuation_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// query-continuation-optional: query-continuation

		//

		public query_continuation_optional query_continuation_optional_2 (query_continuation p_query_continuation)
		{
			query_continuation_optional p_query_continuation_optional_ref = new query_continuation_optional(p_query_continuation);
			p_query_continuation.parent = p_query_continuation_optional_ref;
			Raise_query_continuation_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, query_continuation_optional.production_kind.g_query_continuation_optional_2, p_query_continuation_optional_ref);
			return p_query_continuation_optional_ref;
		}
		#endregion
	};
}
