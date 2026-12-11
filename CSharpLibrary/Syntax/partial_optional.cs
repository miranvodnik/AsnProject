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
	// class associated with syntax rule partial-optional
	//

	[DataContract]
	public class	partial_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule partial-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule partial-optional
		{
			g_partial_optional_1 = 1,	// %empty

			g_partial_optional_2 = 2,	// partial

		};
		#endregion
		#region production markers associated with the syntax rule partial-optional

		// markers associated with production: partial-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: partial-optional -> partial

		public enum production_marker_2 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule partial-optional

		// Constructor declaration(s) associated with production(s) of syntax rule partial-optional

		//
		// Constructor associated with the following production(s)
		// partial-optional -> %empty

		//

		public partial_optional () : base ((uint) ProductionID._partial_optional_ID, (uint) production_kind.g_partial_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// partial-optional -> partial

		//

		public partial_optional (SyntaxTreeToken p_token) : base ((uint) ProductionID._partial_optional_ID, (uint) production_kind.g_partial_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_partial = p_token;
		}

		// Copy constructor

		public partial_optional (partial_optional p_partial_optional) : base (p_partial_optional.id, p_partial_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_partial_optional.appInfo;
			switch ((production_kind) p_partial_optional.kind)
			{
				case production_kind.g_partial_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_partial_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_partial = (p_partial_optional.m_partial != null) ? new SyntaxTreeToken (p_partial_optional.m_partial) : null) != null) m_partial.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "partial_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new partial_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_partial?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule partial-optional

		// Content changing function(s) associated with production(s) of syntax rule partial-optional

		//
		// Content changing function associated with following production(s)
		// partial-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_partial_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// partial-optional -> partial

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_partial_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_partial = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule partial-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_partial != null) && m_partial.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule partial-optional

		//
		// emit production tree node associated with any production of syntax rule partial-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_partial_optional_1:
					// emit syntax tree node associated with production
					// partial-optional: %empty

				break;
				case production_kind.g_partial_optional_2:
					// emit syntax tree node associated with production
					// partial-optional: partial

					s += m_partial.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule partial-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "partial_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_partial_optional_1:
					// emit syntax tree node associated with production
					// partial-optional: %empty

				break;
				case production_kind.g_partial_optional_2:
					// emit syntax tree node associated with production
					// partial-optional: partial

					s += "partial";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule partial-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule partial-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			partial_optional.production_kind kind = (partial_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case partial_optional.production_kind.g_partial_optional_1:
					// traverse syntax tree node associated with production
					// partial-optional: %empty

				break;
				case partial_optional.production_kind.g_partial_optional_2:
					// traverse syntax tree node associated with production
					// partial-optional: partial

						m_partial.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_partial?.reparent (this);
		}

		//
		// initialize object associated with syntax rule partial-optional
		//

		public void _init ()
		{
			m_partial = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule partial-optional

		// counter of all nodes associated with syntax rule partial-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule partial-optional
		[DataMember (Name = "m_partial")] public SyntaxTreeToken m_partial { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule partial-optional

		// delegate function (callback) prototype associated with syntax rule partial-optional
		public delegate bool partial_optional_Callback (SyntaxTreeCallbackReason reason, partial_optional.production_kind kind, partial_optional p_partial_optional);

		// event associated with syntax rule partial-optional
		public event partial_optional_Callback partial_optional_Event;

		// event trigger associated with syntax rule partial-optional
		public bool Raise_partial_optional_Event (SyntaxTreeCallbackReason reason, partial_optional.production_kind kind, partial_optional p_partial_optional)
		{
			bool? status = partial_optional_Event?.Invoke (reason, kind, p_partial_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule partial-optional
		//
		// traverse syntax tree node associated with any production of syntax rule partial-optional
		//

		public void Traverse (partial_optional p_partial_optional)
		{
			if (p_partial_optional.isLocked())
				return;
			p_partial_optional.dolock();
			partial_optional.production_kind kind = (partial_optional.production_kind) p_partial_optional.kind;
			p_partial_optional.turn_reset ();
			if (Raise_partial_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_partial_optional))
			switch (kind)
			{
				case partial_optional.production_kind.g_partial_optional_1:
					// traverse syntax tree node associated with production
					// partial-optional: %empty

				break;
				case partial_optional.production_kind.g_partial_optional_2:
					// traverse syntax tree node associated with production
					// partial-optional: partial

				break;
			}
			Raise_partial_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_partial_optional);
			p_partial_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule partial-optional
		//

		public void TraverseCommon (partial_optional p_partial_optional)
		{
			partial_optional.production_kind kind = (partial_optional.production_kind) p_partial_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_partial_optional))
			switch (kind)
			{
				case partial_optional.production_kind.g_partial_optional_1:
					// traverse syntax tree node associated with production
					// partial-optional: %empty

				break;
				case partial_optional.production_kind.g_partial_optional_2:
					// traverse syntax tree node associated with production
					// partial-optional: partial

						TraverseCommon (p_partial_optional.m_partial);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_partial_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule partial-optional

		//
		// create syntax tree node associated with production
		// partial-optional: %empty

		//

		public partial_optional partial_optional_1 ()
		{
			partial_optional p_partial_optional_ref = new partial_optional();
			Raise_partial_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, partial_optional.production_kind.g_partial_optional_1, p_partial_optional_ref);
			return p_partial_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// partial-optional: partial

		//

		public partial_optional partial_optional_2 (SyntaxTreeToken p_token)
		{
			partial_optional p_partial_optional_ref = new partial_optional(p_token);
			p_token.parent = p_partial_optional_ref;
			Raise_partial_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, partial_optional.production_kind.g_partial_optional_2, p_partial_optional_ref);
			return p_partial_optional_ref;
		}
		#endregion
	};
}
