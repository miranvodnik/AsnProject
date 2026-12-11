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
	// class associated with syntax rule unsafe-modifier
	//

	[DataContract]
	public class	unsafe_modifier : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule unsafe-modifier
		public enum production_kind : ushort	// enumerated production(s) of syntax rule unsafe-modifier
		{
			g_unsafe_modifier_1 = 1,	// unsafe

		};
		#endregion
		#region production markers associated with the syntax rule unsafe-modifier

		// markers associated with production: unsafe-modifier -> unsafe

		public enum production_marker_1 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule unsafe-modifier

		// Constructor declaration(s) associated with production(s) of syntax rule unsafe-modifier

		//
		// Constructor associated with the following production(s)
		// unsafe-modifier -> unsafe

		//

		public unsafe_modifier (SyntaxTreeToken p_token) : base ((uint) ProductionID._unsafe_modifier_ID, (uint) production_kind.g_unsafe_modifier_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_unsafe = p_token;
		}

		public unsafe_modifier () { }

		// Copy constructor

		public unsafe_modifier (unsafe_modifier p_unsafe_modifier) : base (p_unsafe_modifier.id, p_unsafe_modifier.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_unsafe_modifier.appInfo;
			switch ((production_kind) p_unsafe_modifier.kind)
			{
				case production_kind.g_unsafe_modifier_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_unsafe = (p_unsafe_modifier.m_unsafe != null) ? new SyntaxTreeToken (p_unsafe_modifier.m_unsafe) : null) != null) m_unsafe.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "unsafe_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new unsafe_modifier (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_unsafe?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule unsafe-modifier

		// Content changing function(s) associated with production(s) of syntax rule unsafe-modifier

		//
		// Content changing function associated with following production(s)
		// unsafe-modifier -> unsafe

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_unsafe_modifier_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_unsafe = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule unsafe-modifier
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_unsafe != null) && m_unsafe.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule unsafe-modifier

		//
		// emit production tree node associated with any production of syntax rule unsafe-modifier
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_unsafe_modifier_1:
					// emit syntax tree node associated with production
					// unsafe-modifier: unsafe

					s += m_unsafe.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule unsafe-modifier
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "unsafe_modifier (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_unsafe_modifier_1:
					// emit syntax tree node associated with production
					// unsafe-modifier: unsafe

					s += "unsafe";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule unsafe-modifier

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule unsafe-modifier with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			unsafe_modifier.production_kind kind = (unsafe_modifier.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case unsafe_modifier.production_kind.g_unsafe_modifier_1:
					// traverse syntax tree node associated with production
					// unsafe-modifier: unsafe

						m_unsafe.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_unsafe?.reparent (this);
		}

		//
		// initialize object associated with syntax rule unsafe-modifier
		//

		public void _init ()
		{
			m_unsafe = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule unsafe-modifier

		// counter of all nodes associated with syntax rule unsafe-modifier
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule unsafe-modifier
		[DataMember (Name = "m_unsafe")] public SyntaxTreeToken m_unsafe { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule unsafe-modifier

		// delegate function (callback) prototype associated with syntax rule unsafe-modifier
		public delegate bool unsafe_modifier_Callback (SyntaxTreeCallbackReason reason, unsafe_modifier.production_kind kind, unsafe_modifier p_unsafe_modifier);

		// event associated with syntax rule unsafe-modifier
		public event unsafe_modifier_Callback unsafe_modifier_Event;

		// event trigger associated with syntax rule unsafe-modifier
		public bool Raise_unsafe_modifier_Event (SyntaxTreeCallbackReason reason, unsafe_modifier.production_kind kind, unsafe_modifier p_unsafe_modifier)
		{
			bool? status = unsafe_modifier_Event?.Invoke (reason, kind, p_unsafe_modifier);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule unsafe-modifier
		//
		// traverse syntax tree node associated with any production of syntax rule unsafe-modifier
		//

		public void Traverse (unsafe_modifier p_unsafe_modifier)
		{
			if (p_unsafe_modifier.isLocked())
				return;
			p_unsafe_modifier.dolock();
			unsafe_modifier.production_kind kind = (unsafe_modifier.production_kind) p_unsafe_modifier.kind;
			p_unsafe_modifier.turn_reset ();
			if (Raise_unsafe_modifier_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_unsafe_modifier))
			switch (kind)
			{
				case unsafe_modifier.production_kind.g_unsafe_modifier_1:
					// traverse syntax tree node associated with production
					// unsafe-modifier: unsafe

				break;
			}
			Raise_unsafe_modifier_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_unsafe_modifier);
			p_unsafe_modifier.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule unsafe-modifier
		//

		public void TraverseCommon (unsafe_modifier p_unsafe_modifier)
		{
			unsafe_modifier.production_kind kind = (unsafe_modifier.production_kind) p_unsafe_modifier.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_unsafe_modifier))
			switch (kind)
			{
				case unsafe_modifier.production_kind.g_unsafe_modifier_1:
					// traverse syntax tree node associated with production
					// unsafe-modifier: unsafe

						TraverseCommon (p_unsafe_modifier.m_unsafe);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_unsafe_modifier);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule unsafe-modifier

		//
		// create syntax tree node associated with production
		// unsafe-modifier: unsafe

		//

		public unsafe_modifier unsafe_modifier_1 (SyntaxTreeToken p_token)
		{
			unsafe_modifier p_unsafe_modifier_ref = new unsafe_modifier(p_token);
			p_token.parent = p_unsafe_modifier_ref;
			Raise_unsafe_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, unsafe_modifier.production_kind.g_unsafe_modifier_1, p_unsafe_modifier_ref);
			return p_unsafe_modifier_ref;
		}
		#endregion
	};
}
