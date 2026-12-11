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
	// class associated with syntax rule constructor-modifier
	//

	[DataContract]
	public class	constructor_modifier : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule constructor-modifier
		public enum production_kind : ushort	// enumerated production(s) of syntax rule constructor-modifier
		{
			g_constructor_modifier_1 = 1,	// public

			g_constructor_modifier_2 = 2,	// protected

			g_constructor_modifier_3 = 3,	// internal

			g_constructor_modifier_4 = 4,	// private

			g_constructor_modifier_5 = 5,	// extern

			g_constructor_modifier_6 = 6,	// unsafe-modifier

		};
		#endregion
		#region production markers associated with the syntax rule constructor-modifier

		// markers associated with production: constructor-modifier -> public

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: constructor-modifier -> protected

		public enum production_marker_2 : ushort
		{
			final
		};

		// markers associated with production: constructor-modifier -> internal

		public enum production_marker_3 : ushort
		{
			final
		};

		// markers associated with production: constructor-modifier -> private

		public enum production_marker_4 : ushort
		{
			final
		};

		// markers associated with production: constructor-modifier -> extern

		public enum production_marker_5 : ushort
		{
			final
		};

		// markers associated with production: constructor-modifier -> unsafe-modifier

		public enum production_marker_6 : ushort
		{
			m_unsafe_modifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule constructor-modifier

		// Constructor declaration(s) associated with production(s) of syntax rule constructor-modifier

		//
		// Constructor associated with the following production(s)
		// constructor-modifier -> public

		// constructor-modifier -> protected

		// constructor-modifier -> internal

		// constructor-modifier -> private

		// constructor-modifier -> extern

		//

		public constructor_modifier (SyntaxTreeToken p_token, int kind) : base ((uint) ProductionID._constructor_modifier_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_constructor_modifier_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_public = p_token;
				break;
			case production_kind.g_constructor_modifier_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_protected = p_token;
				break;
			case production_kind.g_constructor_modifier_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_internal = p_token;
				break;
			case production_kind.g_constructor_modifier_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_private = p_token;
				break;
			case production_kind.g_constructor_modifier_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_extern = p_token;
				break;
			default:
				{
					string[] args = new string[] { "constructor_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		//
		// Constructor associated with the following production(s)
		// constructor-modifier -> unsafe-modifier

		//

		public constructor_modifier (unsafe_modifier p_unsafe_modifier) : base ((uint) ProductionID._constructor_modifier_ID, (uint) production_kind.g_constructor_modifier_6)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_unsafe_modifier = p_unsafe_modifier;
		}

		public constructor_modifier () { }

		// Copy constructor

		public constructor_modifier (constructor_modifier p_constructor_modifier) : base (p_constructor_modifier.id, p_constructor_modifier.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_constructor_modifier.appInfo;
			switch ((production_kind) p_constructor_modifier.kind)
			{
				case production_kind.g_constructor_modifier_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_public = (p_constructor_modifier.m_public != null) ? new SyntaxTreeToken (p_constructor_modifier.m_public) : null) != null) m_public.parent = this;
					break;
				case production_kind.g_constructor_modifier_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_protected = (p_constructor_modifier.m_protected != null) ? new SyntaxTreeToken (p_constructor_modifier.m_protected) : null) != null) m_protected.parent = this;
					break;
				case production_kind.g_constructor_modifier_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_internal = (p_constructor_modifier.m_internal != null) ? new SyntaxTreeToken (p_constructor_modifier.m_internal) : null) != null) m_internal.parent = this;
					break;
				case production_kind.g_constructor_modifier_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_private = (p_constructor_modifier.m_private != null) ? new SyntaxTreeToken (p_constructor_modifier.m_private) : null) != null) m_private.parent = this;
					break;
				case production_kind.g_constructor_modifier_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_extern = (p_constructor_modifier.m_extern != null) ? new SyntaxTreeToken (p_constructor_modifier.m_extern) : null) != null) m_extern.parent = this;
					break;
				case production_kind.g_constructor_modifier_6:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_unsafe_modifier = (p_constructor_modifier.m_unsafe_modifier != null) ? new unsafe_modifier (p_constructor_modifier.m_unsafe_modifier) : null) != null) m_unsafe_modifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "constructor_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new constructor_modifier (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_public?.Dispose ();
			m_protected?.Dispose ();
			m_internal?.Dispose ();
			m_private?.Dispose ();
			m_extern?.Dispose ();
			m_unsafe_modifier?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule constructor-modifier

		// Content changing function(s) associated with production(s) of syntax rule constructor-modifier

		//
		// Content changing function associated with following production(s)
		// constructor-modifier -> public

		// constructor-modifier -> protected

		// constructor-modifier -> internal

		// constructor-modifier -> private

		// constructor-modifier -> extern

		//

		public void change(SyntaxTreeToken p_token, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_constructor_modifier_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_public = p_token;
				break;
			case production_kind.g_constructor_modifier_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_protected = p_token;
				break;
			case production_kind.g_constructor_modifier_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_internal = p_token;
				break;
			case production_kind.g_constructor_modifier_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_private = p_token;
				break;
			case production_kind.g_constructor_modifier_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_extern = p_token;
				break;
			default:
				{
					string[] args = new string[] { "constructor_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// constructor-modifier -> unsafe-modifier

		//

		public void change(unsafe_modifier p_unsafe_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_constructor_modifier_6;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_unsafe_modifier = p_unsafe_modifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule constructor-modifier
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_public != null) && m_public.checkInclusion (element) ||
				(m_protected != null) && m_protected.checkInclusion (element) ||
				(m_internal != null) && m_internal.checkInclusion (element) ||
				(m_private != null) && m_private.checkInclusion (element) ||
				(m_extern != null) && m_extern.checkInclusion (element) ||
				(m_unsafe_modifier != null) && m_unsafe_modifier.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule constructor-modifier

		//
		// emit production tree node associated with any production of syntax rule constructor-modifier
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_constructor_modifier_1:
					// emit syntax tree node associated with production
					// constructor-modifier: public

					s += m_public.Emit (depth - 1);
				break;
				case production_kind.g_constructor_modifier_2:
					// emit syntax tree node associated with production
					// constructor-modifier: protected

					s += m_protected.Emit (depth - 1);
				break;
				case production_kind.g_constructor_modifier_3:
					// emit syntax tree node associated with production
					// constructor-modifier: internal

					s += m_internal.Emit (depth - 1);
				break;
				case production_kind.g_constructor_modifier_4:
					// emit syntax tree node associated with production
					// constructor-modifier: private

					s += m_private.Emit (depth - 1);
				break;
				case production_kind.g_constructor_modifier_5:
					// emit syntax tree node associated with production
					// constructor-modifier: extern

					s += m_extern.Emit (depth - 1);
				break;
				case production_kind.g_constructor_modifier_6:
					// emit syntax tree node associated with production
					// constructor-modifier: unsafe-modifier

					s += m_unsafe_modifier.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule constructor-modifier
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "constructor_modifier (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_constructor_modifier_1:
					// emit syntax tree node associated with production
					// constructor-modifier: public

					s += "public";
				break;
				case production_kind.g_constructor_modifier_2:
					// emit syntax tree node associated with production
					// constructor-modifier: protected

					s += "protected";
				break;
				case production_kind.g_constructor_modifier_3:
					// emit syntax tree node associated with production
					// constructor-modifier: internal

					s += "internal";
				break;
				case production_kind.g_constructor_modifier_4:
					// emit syntax tree node associated with production
					// constructor-modifier: private

					s += "private";
				break;
				case production_kind.g_constructor_modifier_5:
					// emit syntax tree node associated with production
					// constructor-modifier: extern

					s += "extern";
				break;
				case production_kind.g_constructor_modifier_6:
					// emit syntax tree node associated with production
					// constructor-modifier: unsafe-modifier

					s += m_unsafe_modifier.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule constructor-modifier

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule constructor-modifier with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			constructor_modifier.production_kind kind = (constructor_modifier.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case constructor_modifier.production_kind.g_constructor_modifier_1:
					// traverse syntax tree node associated with production
					// constructor-modifier: public

						m_public.Visit (visitor, appData);
				break;
				case constructor_modifier.production_kind.g_constructor_modifier_2:
					// traverse syntax tree node associated with production
					// constructor-modifier: protected

						m_protected.Visit (visitor, appData);
				break;
				case constructor_modifier.production_kind.g_constructor_modifier_3:
					// traverse syntax tree node associated with production
					// constructor-modifier: internal

						m_internal.Visit (visitor, appData);
				break;
				case constructor_modifier.production_kind.g_constructor_modifier_4:
					// traverse syntax tree node associated with production
					// constructor-modifier: private

						m_private.Visit (visitor, appData);
				break;
				case constructor_modifier.production_kind.g_constructor_modifier_5:
					// traverse syntax tree node associated with production
					// constructor-modifier: extern

						m_extern.Visit (visitor, appData);
				break;
				case constructor_modifier.production_kind.g_constructor_modifier_6:
					// traverse syntax tree node associated with production
					// constructor-modifier: unsafe-modifier

						m_unsafe_modifier.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_public?.reparent (this);
			m_protected?.reparent (this);
			m_internal?.reparent (this);
			m_private?.reparent (this);
			m_extern?.reparent (this);
			m_unsafe_modifier?.reparent (this);
		}

		//
		// initialize object associated with syntax rule constructor-modifier
		//

		public void _init ()
		{
			m_public = null;
			m_protected = null;
			m_internal = null;
			m_private = null;
			m_extern = null;
			m_unsafe_modifier = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule constructor-modifier

		// counter of all nodes associated with syntax rule constructor-modifier
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule constructor-modifier
		[DataMember (Name = "m_public")] public SyntaxTreeToken m_public { get; private set; }
		[DataMember (Name = "m_protected")] public SyntaxTreeToken m_protected { get; private set; }
		[DataMember (Name = "m_internal")] public SyntaxTreeToken m_internal { get; private set; }
		[DataMember (Name = "m_private")] public SyntaxTreeToken m_private { get; private set; }
		[DataMember (Name = "m_extern")] public SyntaxTreeToken m_extern { get; private set; }
		[DataMember (Name = "m_unsafe_modifier")] public unsafe_modifier m_unsafe_modifier { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule constructor-modifier

		// delegate function (callback) prototype associated with syntax rule constructor-modifier
		public delegate bool constructor_modifier_Callback (SyntaxTreeCallbackReason reason, constructor_modifier.production_kind kind, constructor_modifier p_constructor_modifier);

		// event associated with syntax rule constructor-modifier
		public event constructor_modifier_Callback constructor_modifier_Event;

		// event trigger associated with syntax rule constructor-modifier
		public bool Raise_constructor_modifier_Event (SyntaxTreeCallbackReason reason, constructor_modifier.production_kind kind, constructor_modifier p_constructor_modifier)
		{
			bool? status = constructor_modifier_Event?.Invoke (reason, kind, p_constructor_modifier);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule constructor-modifier
		//
		// traverse syntax tree node associated with any production of syntax rule constructor-modifier
		//

		public void Traverse (constructor_modifier p_constructor_modifier)
		{
			if (p_constructor_modifier.isLocked())
				return;
			p_constructor_modifier.dolock();
			constructor_modifier.production_kind kind = (constructor_modifier.production_kind) p_constructor_modifier.kind;
			p_constructor_modifier.turn_reset ();
			if (Raise_constructor_modifier_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_constructor_modifier))
			switch (kind)
			{
				case constructor_modifier.production_kind.g_constructor_modifier_1:
					// traverse syntax tree node associated with production
					// constructor-modifier: public

				break;
				case constructor_modifier.production_kind.g_constructor_modifier_2:
					// traverse syntax tree node associated with production
					// constructor-modifier: protected

				break;
				case constructor_modifier.production_kind.g_constructor_modifier_3:
					// traverse syntax tree node associated with production
					// constructor-modifier: internal

				break;
				case constructor_modifier.production_kind.g_constructor_modifier_4:
					// traverse syntax tree node associated with production
					// constructor-modifier: private

				break;
				case constructor_modifier.production_kind.g_constructor_modifier_5:
					// traverse syntax tree node associated with production
					// constructor-modifier: extern

				break;
				case constructor_modifier.production_kind.g_constructor_modifier_6:
					// traverse syntax tree node associated with production
					// constructor-modifier: unsafe-modifier

					if (Raise_constructor_modifier_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constructor_modifier))
						Traverse (p_constructor_modifier.m_unsafe_modifier);
					p_constructor_modifier.turn_inc ();
					Raise_constructor_modifier_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constructor_modifier);
				break;
			}
			Raise_constructor_modifier_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_constructor_modifier);
			p_constructor_modifier.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule constructor-modifier
		//

		public void TraverseCommon (constructor_modifier p_constructor_modifier)
		{
			constructor_modifier.production_kind kind = (constructor_modifier.production_kind) p_constructor_modifier.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_constructor_modifier))
			switch (kind)
			{
				case constructor_modifier.production_kind.g_constructor_modifier_1:
					// traverse syntax tree node associated with production
					// constructor-modifier: public

						TraverseCommon (p_constructor_modifier.m_public);
				break;
				case constructor_modifier.production_kind.g_constructor_modifier_2:
					// traverse syntax tree node associated with production
					// constructor-modifier: protected

						TraverseCommon (p_constructor_modifier.m_protected);
				break;
				case constructor_modifier.production_kind.g_constructor_modifier_3:
					// traverse syntax tree node associated with production
					// constructor-modifier: internal

						TraverseCommon (p_constructor_modifier.m_internal);
				break;
				case constructor_modifier.production_kind.g_constructor_modifier_4:
					// traverse syntax tree node associated with production
					// constructor-modifier: private

						TraverseCommon (p_constructor_modifier.m_private);
				break;
				case constructor_modifier.production_kind.g_constructor_modifier_5:
					// traverse syntax tree node associated with production
					// constructor-modifier: extern

						TraverseCommon (p_constructor_modifier.m_extern);
				break;
				case constructor_modifier.production_kind.g_constructor_modifier_6:
					// traverse syntax tree node associated with production
					// constructor-modifier: unsafe-modifier

						TraverseCommon (p_constructor_modifier.m_unsafe_modifier);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_constructor_modifier);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule constructor-modifier

		//
		// create syntax tree node associated with production
		// constructor-modifier: public

		//

		public constructor_modifier constructor_modifier_1 (SyntaxTreeToken p_token)
		{
			constructor_modifier p_constructor_modifier_ref = new constructor_modifier(p_token, 1);
			p_token.parent = p_constructor_modifier_ref;
			Raise_constructor_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, constructor_modifier.production_kind.g_constructor_modifier_1, p_constructor_modifier_ref);
			return p_constructor_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// constructor-modifier: protected

		//

		public constructor_modifier constructor_modifier_2 (SyntaxTreeToken p_token)
		{
			constructor_modifier p_constructor_modifier_ref = new constructor_modifier(p_token, 2);
			p_token.parent = p_constructor_modifier_ref;
			Raise_constructor_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, constructor_modifier.production_kind.g_constructor_modifier_2, p_constructor_modifier_ref);
			return p_constructor_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// constructor-modifier: internal

		//

		public constructor_modifier constructor_modifier_3 (SyntaxTreeToken p_token)
		{
			constructor_modifier p_constructor_modifier_ref = new constructor_modifier(p_token, 3);
			p_token.parent = p_constructor_modifier_ref;
			Raise_constructor_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, constructor_modifier.production_kind.g_constructor_modifier_3, p_constructor_modifier_ref);
			return p_constructor_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// constructor-modifier: private

		//

		public constructor_modifier constructor_modifier_4 (SyntaxTreeToken p_token)
		{
			constructor_modifier p_constructor_modifier_ref = new constructor_modifier(p_token, 4);
			p_token.parent = p_constructor_modifier_ref;
			Raise_constructor_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, constructor_modifier.production_kind.g_constructor_modifier_4, p_constructor_modifier_ref);
			return p_constructor_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// constructor-modifier: extern

		//

		public constructor_modifier constructor_modifier_5 (SyntaxTreeToken p_token)
		{
			constructor_modifier p_constructor_modifier_ref = new constructor_modifier(p_token, 5);
			p_token.parent = p_constructor_modifier_ref;
			Raise_constructor_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, constructor_modifier.production_kind.g_constructor_modifier_5, p_constructor_modifier_ref);
			return p_constructor_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// constructor-modifier: unsafe-modifier

		//

		public constructor_modifier constructor_modifier_6 (unsafe_modifier p_unsafe_modifier)
		{
			constructor_modifier p_constructor_modifier_ref = new constructor_modifier(p_unsafe_modifier);
			p_unsafe_modifier.parent = p_constructor_modifier_ref;
			Raise_constructor_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, constructor_modifier.production_kind.g_constructor_modifier_6, p_constructor_modifier_ref);
			return p_constructor_modifier_ref;
		}
		#endregion
	};
}
