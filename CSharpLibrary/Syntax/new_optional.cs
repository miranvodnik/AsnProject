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
	// class associated with syntax rule new-optional
	//

	[DataContract]
	public class	new_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule new-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule new-optional
		{
			g_new_optional_1 = 1,	// %empty

			g_new_optional_2 = 2,	// new

		};
		#endregion
		#region production markers associated with the syntax rule new-optional

		// markers associated with production: new-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: new-optional -> new

		public enum production_marker_2 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule new-optional

		// Constructor declaration(s) associated with production(s) of syntax rule new-optional

		//
		// Constructor associated with the following production(s)
		// new-optional -> %empty

		//

		public new_optional () : base ((uint) ProductionID._new_optional_ID, (uint) production_kind.g_new_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// new-optional -> new

		//

		public new_optional (SyntaxTreeToken p_token) : base ((uint) ProductionID._new_optional_ID, (uint) production_kind.g_new_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_new = p_token;
		}

		// Copy constructor

		public new_optional (new_optional p_new_optional) : base (p_new_optional.id, p_new_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_new_optional.appInfo;
			switch ((production_kind) p_new_optional.kind)
			{
				case production_kind.g_new_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_new_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_new = (p_new_optional.m_new != null) ? new SyntaxTreeToken (p_new_optional.m_new) : null) != null) m_new.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "new_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new new_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_new?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule new-optional

		// Content changing function(s) associated with production(s) of syntax rule new-optional

		//
		// Content changing function associated with following production(s)
		// new-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_new_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// new-optional -> new

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_new_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_new = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule new-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_new != null) && m_new.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule new-optional

		//
		// emit production tree node associated with any production of syntax rule new-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_new_optional_1:
					// emit syntax tree node associated with production
					// new-optional: %empty

				break;
				case production_kind.g_new_optional_2:
					// emit syntax tree node associated with production
					// new-optional: new

					s += m_new.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule new-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "new_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_new_optional_1:
					// emit syntax tree node associated with production
					// new-optional: %empty

				break;
				case production_kind.g_new_optional_2:
					// emit syntax tree node associated with production
					// new-optional: new

					s += "new";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule new-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule new-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			new_optional.production_kind kind = (new_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case new_optional.production_kind.g_new_optional_1:
					// traverse syntax tree node associated with production
					// new-optional: %empty

				break;
				case new_optional.production_kind.g_new_optional_2:
					// traverse syntax tree node associated with production
					// new-optional: new

						m_new.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_new?.reparent (this);
		}

		//
		// initialize object associated with syntax rule new-optional
		//

		public void _init ()
		{
			m_new = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule new-optional

		// counter of all nodes associated with syntax rule new-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule new-optional
		[DataMember (Name = "m_new")] public SyntaxTreeToken m_new { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule new-optional

		// delegate function (callback) prototype associated with syntax rule new-optional
		public delegate bool new_optional_Callback (SyntaxTreeCallbackReason reason, new_optional.production_kind kind, new_optional p_new_optional);

		// event associated with syntax rule new-optional
		public event new_optional_Callback new_optional_Event;

		// event trigger associated with syntax rule new-optional
		public bool Raise_new_optional_Event (SyntaxTreeCallbackReason reason, new_optional.production_kind kind, new_optional p_new_optional)
		{
			bool? status = new_optional_Event?.Invoke (reason, kind, p_new_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule new-optional
		//
		// traverse syntax tree node associated with any production of syntax rule new-optional
		//

		public void Traverse (new_optional p_new_optional)
		{
			if (p_new_optional.isLocked())
				return;
			p_new_optional.dolock();
			new_optional.production_kind kind = (new_optional.production_kind) p_new_optional.kind;
			p_new_optional.turn_reset ();
			if (Raise_new_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_new_optional))
			switch (kind)
			{
				case new_optional.production_kind.g_new_optional_1:
					// traverse syntax tree node associated with production
					// new-optional: %empty

				break;
				case new_optional.production_kind.g_new_optional_2:
					// traverse syntax tree node associated with production
					// new-optional: new

				break;
			}
			Raise_new_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_new_optional);
			p_new_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule new-optional
		//

		public void TraverseCommon (new_optional p_new_optional)
		{
			new_optional.production_kind kind = (new_optional.production_kind) p_new_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_new_optional))
			switch (kind)
			{
				case new_optional.production_kind.g_new_optional_1:
					// traverse syntax tree node associated with production
					// new-optional: %empty

				break;
				case new_optional.production_kind.g_new_optional_2:
					// traverse syntax tree node associated with production
					// new-optional: new

						TraverseCommon (p_new_optional.m_new);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_new_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule new-optional

		//
		// create syntax tree node associated with production
		// new-optional: %empty

		//

		public new_optional new_optional_1 ()
		{
			new_optional p_new_optional_ref = new new_optional();
			Raise_new_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, new_optional.production_kind.g_new_optional_1, p_new_optional_ref);
			return p_new_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// new-optional: new

		//

		public new_optional new_optional_2 (SyntaxTreeToken p_token)
		{
			new_optional p_new_optional_ref = new new_optional(p_token);
			p_token.parent = p_new_optional_ref;
			Raise_new_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, new_optional.production_kind.g_new_optional_2, p_new_optional_ref);
			return p_new_optional_ref;
		}
		#endregion
	};
}
