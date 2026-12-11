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
	// class associated with syntax rule async-optional
	//

	[DataContract]
	public class	async_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule async-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule async-optional
		{
			g_async_optional_1 = 1,	// %empty

			g_async_optional_2 = 2,	// async

		};
		#endregion
		#region production markers associated with the syntax rule async-optional

		// markers associated with production: async-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: async-optional -> async

		public enum production_marker_2 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule async-optional

		// Constructor declaration(s) associated with production(s) of syntax rule async-optional

		//
		// Constructor associated with the following production(s)
		// async-optional -> %empty

		//

		public async_optional () : base ((uint) ProductionID._async_optional_ID, (uint) production_kind.g_async_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// async-optional -> async

		//

		public async_optional (SyntaxTreeToken p_token) : base ((uint) ProductionID._async_optional_ID, (uint) production_kind.g_async_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_async = p_token;
		}

		// Copy constructor

		public async_optional (async_optional p_async_optional) : base (p_async_optional.id, p_async_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_async_optional.appInfo;
			switch ((production_kind) p_async_optional.kind)
			{
				case production_kind.g_async_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_async_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_async = (p_async_optional.m_async != null) ? new SyntaxTreeToken (p_async_optional.m_async) : null) != null) m_async.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "async_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new async_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_async?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule async-optional

		// Content changing function(s) associated with production(s) of syntax rule async-optional

		//
		// Content changing function associated with following production(s)
		// async-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_async_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// async-optional -> async

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_async_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_async = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule async-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_async != null) && m_async.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule async-optional

		//
		// emit production tree node associated with any production of syntax rule async-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_async_optional_1:
					// emit syntax tree node associated with production
					// async-optional: %empty

				break;
				case production_kind.g_async_optional_2:
					// emit syntax tree node associated with production
					// async-optional: async

					s += m_async.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule async-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "async_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_async_optional_1:
					// emit syntax tree node associated with production
					// async-optional: %empty

				break;
				case production_kind.g_async_optional_2:
					// emit syntax tree node associated with production
					// async-optional: async

					s += "async";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule async-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule async-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			async_optional.production_kind kind = (async_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case async_optional.production_kind.g_async_optional_1:
					// traverse syntax tree node associated with production
					// async-optional: %empty

				break;
				case async_optional.production_kind.g_async_optional_2:
					// traverse syntax tree node associated with production
					// async-optional: async

						m_async.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_async?.reparent (this);
		}

		//
		// initialize object associated with syntax rule async-optional
		//

		public void _init ()
		{
			m_async = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule async-optional

		// counter of all nodes associated with syntax rule async-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule async-optional
		[DataMember (Name = "m_async")] public SyntaxTreeToken m_async { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule async-optional

		// delegate function (callback) prototype associated with syntax rule async-optional
		public delegate bool async_optional_Callback (SyntaxTreeCallbackReason reason, async_optional.production_kind kind, async_optional p_async_optional);

		// event associated with syntax rule async-optional
		public event async_optional_Callback async_optional_Event;

		// event trigger associated with syntax rule async-optional
		public bool Raise_async_optional_Event (SyntaxTreeCallbackReason reason, async_optional.production_kind kind, async_optional p_async_optional)
		{
			bool? status = async_optional_Event?.Invoke (reason, kind, p_async_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule async-optional
		//
		// traverse syntax tree node associated with any production of syntax rule async-optional
		//

		public void Traverse (async_optional p_async_optional)
		{
			if (p_async_optional.isLocked())
				return;
			p_async_optional.dolock();
			async_optional.production_kind kind = (async_optional.production_kind) p_async_optional.kind;
			p_async_optional.turn_reset ();
			if (Raise_async_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_async_optional))
			switch (kind)
			{
				case async_optional.production_kind.g_async_optional_1:
					// traverse syntax tree node associated with production
					// async-optional: %empty

				break;
				case async_optional.production_kind.g_async_optional_2:
					// traverse syntax tree node associated with production
					// async-optional: async

				break;
			}
			Raise_async_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_async_optional);
			p_async_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule async-optional
		//

		public void TraverseCommon (async_optional p_async_optional)
		{
			async_optional.production_kind kind = (async_optional.production_kind) p_async_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_async_optional))
			switch (kind)
			{
				case async_optional.production_kind.g_async_optional_1:
					// traverse syntax tree node associated with production
					// async-optional: %empty

				break;
				case async_optional.production_kind.g_async_optional_2:
					// traverse syntax tree node associated with production
					// async-optional: async

						TraverseCommon (p_async_optional.m_async);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_async_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule async-optional

		//
		// create syntax tree node associated with production
		// async-optional: %empty

		//

		public async_optional async_optional_1 ()
		{
			async_optional p_async_optional_ref = new async_optional();
			Raise_async_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, async_optional.production_kind.g_async_optional_1, p_async_optional_ref);
			return p_async_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// async-optional: async

		//

		public async_optional async_optional_2 (SyntaxTreeToken p_token)
		{
			async_optional p_async_optional_ref = new async_optional(p_token);
			p_token.parent = p_async_optional_ref;
			Raise_async_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, async_optional.production_kind.g_async_optional_2, p_async_optional_ref);
			return p_async_optional_ref;
		}
		#endregion
	};
}
